// Ad attribution: the utm_* parameters an ad's link brings are kept for the visit and passed on to the store links,
// so installs are credited to the campaign. Google Play reads them from `referrer` (shown in Play Console's
// acquisition reports); the App Store takes a campaign token `ct` (App Store Connect › App Analytics › Sources).

const keys = ["utm_source", "utm_medium", "utm_campaign", "utm_content", "utm_term"] as const;
const storageKey = "ssr.utm";

export type Utm = Partial<Record<(typeof keys)[number], string>>;

export function readUtm(): Utm {
  const fromUrl: Utm = {};
  const params = new URLSearchParams(window.location.search);
  for (const k of keys) {
    const v = params.get(k);
    if (v) fromUrl[k] = v.slice(0, 100);
  }
  try {
    if (Object.keys(fromUrl).length) sessionStorage.setItem(storageKey, JSON.stringify(fromUrl));
    else return JSON.parse(sessionStorage.getItem(storageKey) || "{}") as Utm;
  } catch {
    // Storage off (private mode): the parameters still work on this page.
  }
  return fromUrl;
}

// The store link with the campaign added; links to other places come back unchanged.
export function withUtm(href: string, utm: Utm): string {
  if (!Object.keys(utm).length) return href;
  let url: URL;
  try {
    url = new URL(href);
  } catch {
    return href;
  }
  if (url.hostname === "play.google.com") {
    const referrer = new URLSearchParams(utm as Record<string, string>).toString();
    url.searchParams.set("referrer", referrer);
  } else if (url.hostname === "apps.apple.com" && utm.utm_campaign) {
    url.searchParams.set("ct", `${utm.utm_source ? `${utm.utm_source}-` : ""}${utm.utm_campaign}`.slice(0, 40));
  } else if (url.hostname.endsWith("microsoft.com") && utm.utm_campaign) {
    url.searchParams.set("cid", utm.utm_campaign);
  } else {
    return href;
  }
  return url.toString();
}
