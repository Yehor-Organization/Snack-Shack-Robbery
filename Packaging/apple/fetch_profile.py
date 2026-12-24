#!/usr/bin/env python3
"""Gets an App Store provisioning profile from Apple, through the App Store Connect API, for the publish workflow.

Finds an active profile of the given type for the bundle ID that holds the signing certificate (by serial number), and
creates one if there isn't one, so a profile never has to be made or renewed by hand. Writes the profile file to --out.

Needs the App Store Connect API key in APPSTORE_KEY_ID, APPSTORE_ISSUER_ID and APPSTORE_PRIVATE_KEY (the .p8 file's
contents), with access to Certificates, Identifiers & Profiles. Uses only the standard library and the openssl command. With --create-app-id it also registers a missing App ID
(the Apple Watch app's). With --capability (APPLE_ID_AUTH: Sign in with Apple) it turns that capability on for the App ID
when it's off, and then makes a fresh profile: the ones made before don't carry its entitlement, and signing would fail.

  fetch_profile.py --bundle-id com.example.app --type IOS_APP_STORE --cert-serial 1A2B... --out app.mobileprovision
"""

import argparse
import base64
import json
import os
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.parse
import urllib.request

API = "https://api.appstoreconnect.apple.com/v1"


def fail(message: str):
    """Stops with the reason, also as a GitHub Actions error so it shows on the run's page without opening the log."""
    detail = message.replace("%", "%25").replace(chr(13), "").replace(chr(10), "%0A")
    print(f"::error title=Provisioning profile::{detail}", flush=True)
    sys.exit(message)


def b64url(data: bytes) -> str:
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()


def der_to_raw(sig: bytes) -> bytes:
    """openssl signs ECDSA as DER (SEQUENCE of two INTEGERs); a JWT wants r and s as 32 bytes each."""
    def read_len(i):
        n = sig[i]
        if n < 0x80:
            return n, i + 1
        count = n & 0x7F
        return int.from_bytes(sig[i + 1:i + 1 + count], "big"), i + 1 + count

    if sig[0] != 0x30:
        raise ValueError("Unexpected signature format")
    _, i = read_len(1)
    parts = []
    for _ in range(2):
        if sig[i] != 0x02:
            raise ValueError("Unexpected signature format")
        length, i = read_len(i + 1)
        parts.append(sig[i:i + length].lstrip(b"\x00").rjust(32, b"\x00"))
        i += length
    return parts[0] + parts[1]


def make_token(key_id: str, issuer_id: str, private_key: str) -> str:
    header = {"alg": "ES256", "kid": key_id, "typ": "JWT"}
    now = int(time.time())
    payload = {"iss": issuer_id, "iat": now, "exp": now + 15 * 60, "aud": "appstoreconnect-v1"}
    signing_input = f"{b64url(json.dumps(header).encode())}.{b64url(json.dumps(payload).encode())}"

    with tempfile.NamedTemporaryFile("w", suffix=".p8", delete=False) as f:
        f.write(private_key.strip() + "\n")
        key_path = f.name
    try:
        der = subprocess.run(["openssl", "dgst", "-sha256", "-sign", key_path],
                             input=signing_input.encode(), capture_output=True, check=True).stdout
    finally:
        os.remove(key_path)
    return f"{signing_input}.{b64url(der_to_raw(der))}"


class Api:
    def __init__(self, token: str):
        self.token = token

    def call(self, method: str, path: str, body=None):
        url = path if path.startswith("http") else API + path
        data = json.dumps(body).encode() if body is not None else None
        req = urllib.request.Request(url, data=data, method=method, headers={
            "Authorization": f"Bearer {self.token}", "Content-Type": "application/json"})
        try:
            with urllib.request.urlopen(req) as resp:
                return json.load(resp)
        except urllib.error.HTTPError as e:
            detail = e.read().decode(errors="replace")
            fail(f"App Store Connect API: {method} {url} failed with {e.code}\n{detail}")

    def all(self, path: str):
        """Every item of a list endpoint, following the pages."""
        items, url = [], path
        while url:
            page = self.call("GET", url)
            items += page.get("data", [])
            url = page.get("links", {}).get("next")
        return items


def norm_serial(serial: str) -> str:
    return serial.replace(":", "").upper().lstrip("0")


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--bundle-id", required=True)
    p.add_argument("--type", required=True, help="IOS_APP_STORE, MAC_CATALYST_APP_STORE, MAC_APP_STORE, ...")
    p.add_argument("--cert-serial", required=True, help="Serial number of the signing certificate (hex)")
    p.add_argument("--out", required=True)
    p.add_argument("--create-app-id", metavar="NAME",
                   help="Register the App ID under this name when the account doesn't have it (an iOS-platform one, "
                        "no capabilities: what an Apple Watch app needs)")
    p.add_argument("--capability", action="append", default=[], metavar="TYPE",
                   help="A capability the App ID must have, turned on when it's off (APPLE_ID_AUTH: Sign in with Apple)")
    args = p.parse_args()

    env = {name: os.environ.get(name, "") for name in ("APPSTORE_KEY_ID", "APPSTORE_ISSUER_ID", "APPSTORE_PRIVATE_KEY")}
    missing = [name for name, value in env.items() if not value]
    if missing:
        fail(f"{', '.join(missing)} secret is not set")

    api = Api(make_token(env["APPSTORE_KEY_ID"], env["APPSTORE_ISSUER_ID"], env["APPSTORE_PRIVATE_KEY"]))

    # filter[identifier] also matches longer IDs (the watch app's), so pick the exact one.
    query = urllib.parse.urlencode({"filter[identifier]": args.bundle_id, "limit": 200})
    bundle = next((b for b in api.all(f"/bundleIds?{query}") if b["attributes"]["identifier"] == args.bundle_id), None)
    if not bundle and args.create_app_id:
        # watchOS apps are registered on the iOS platform, as the developer site does.
        print(f"No App ID {args.bundle_id} yet; registering it as \"{args.create_app_id}\"")
        bundle = api.call("POST", "/bundleIds", {"data": {
            "type": "bundleIds",
            "attributes": {"identifier": args.bundle_id, "name": args.create_app_id, "platform": "IOS"},
        }})["data"]
    if not bundle:
        fail(f"No App ID {args.bundle_id} in the developer account (Certificates, Identifiers & Profiles)")

    # Capabilities the build's entitlements need, turned on where they're off (Sign in with Apple as the primary App ID).
    added = False
    if args.capability:
        have = {c["attributes"].get("capabilityType") for c in api.all(f"/bundleIds/{bundle['id']}/bundleIdCapabilities")}
        for capability in args.capability:
            if capability in have:
                continue
            print(f"Turning on {capability} for {args.bundle_id}")
            attributes = {"capabilityType": capability}
            if capability == "APPLE_ID_AUTH":
                attributes["settings"] = [{"key": "APPLE_ID_AUTH_APP_CONSENT", "options": [{"key": "PRIMARY_APP_CONSENT"}]}]
            api.call("POST", "/bundleIdCapabilities", {"data": {
                "type": "bundleIdCapabilities",
                "attributes": attributes,
                "relationships": {"bundleId": {"data": {"type": "bundleIds", "id": bundle["id"]}}},
            }})
            added = True

    serial = norm_serial(args.cert_serial)
    cert = next((c for c in api.all("/certificates?limit=200")
                 if norm_serial(c["attributes"].get("serialNumber", "")) == serial), None)
    if not cert:
        fail(f"The signing certificate (serial {serial}) isn't in the developer account; is it revoked?")
    print(f"Certificate: {cert['attributes'].get('name')} ({cert['attributes'].get('certificateType')}), "
          f"expires {cert['attributes'].get('expirationDate')}")

    profile = None
    # A capability just turned on: the profiles made before don't carry it, so a fresh one.
    for candidate in [] if added else api.all(f"/bundleIds/{bundle['id']}/profiles?limit=200"):
        attrs = candidate["attributes"]
        if attrs["profileType"] != args.type or attrs["profileState"] != "ACTIVE":
            continue
        cert_ids = {c["id"] for c in api.all(f"/profiles/{candidate['id']}/certificates?limit=200")}
        if cert["id"] in cert_ids:
            profile = candidate
            break

    if profile:
        print(f"Using the existing profile {profile['attributes']['name']}")
    else:
        name = f"{args.bundle_id} {args.type} {time.strftime('%Y-%m-%d')}"
        print(f"No active {args.type} profile for {args.bundle_id} with this certificate; creating {name}")
        profile = api.call("POST", "/profiles", {"data": {
            "type": "profiles",
            "attributes": {"name": name, "profileType": args.type},
            "relationships": {
                "bundleId": {"data": {"type": "bundleIds", "id": bundle["id"]}},
                "certificates": {"data": [{"type": "certificates", "id": cert["id"]}]},
            },
        }})["data"]

    attrs = profile["attributes"]
    with open(args.out, "wb") as f:
        f.write(base64.b64decode(attrs["profileContent"]))
    print(f"Profile: {attrs['name']} ({attrs['uuid']}), expires {attrs['expirationDate']}")


if __name__ == "__main__":
    main()
