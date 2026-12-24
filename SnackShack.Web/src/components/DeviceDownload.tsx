"use client";

import { useSyncExternalStore } from "react";
import { readUtm, withUtm } from "@/lib/attribution";
import { platforms, type Platform } from "@/lib/site";
import { detect } from "./DownloadButton";
import { AndroidLogo, AppleLogo, WindowsLogo } from "@/kit";
import styles from "./DeviceDownload.module.css";

type Device = { id: Platform["id"]; name: string; store: string; url: string | null };

const logos: Partial<Record<Platform["id"], React.ReactNode>> = {
  ios: <AppleLogo size={24} />,
  mac: <AppleLogo size={24} />,
  android: <AndroidLogo size={24} />,
  windows: <WindowsLogo size={22} />,
};

// The device this page is open on, worked out in the browser (so the static page renders nothing for it first).
let device: Device | null | undefined;
function getDevice() {
  if (device === undefined) {
    const id = detect();
    const platform = platforms.find((p) => p.id === id);
    device = platform
      ? {
          id: platform.id,
          name: platform.id === "ios" ? (/iPad/i.test(navigator.userAgent) || (navigator.maxTouchPoints > 1 && /Macintosh/.test(navigator.userAgent)) ? "iPad" : "iPhone") : platform.name,
          store: platform.store,
          url: platform.url ? withUtm(platform.url, readUtm()) : null,
        }
      : null;
  }
  return device;
}
const subscribe = () => () => {};

/**
 * Above the store cards: one big button for the device this is open on ("Download for Android · Google Play"). When
 * that device's app isn't out yet, it says so instead; on a device it can't tell (Linux, a bot), nothing: the cards
 * under it have every platform.
 */
export function DeviceDownload() {
  const d = useSyncExternalStore(subscribe, getDevice, () => null);
  if (!d) return null;
  if (!d.url)
    return (
      <p className={styles.soon}>
        {logos[d.id]}
        <span>
          Snack Shack Robbery for {d.name} is coming soon. Get it on another device below.
        </span>
      </p>
    );
  return (
    <a href={d.url} className={styles.button} target="_blank" rel="noopener noreferrer" data-store>
      {logos[d.id]}
      <span className={styles.text}>
        <strong>Download for {d.name}</strong>
        <small>On {d.store}</small>
      </span>
    </a>
  );
}
