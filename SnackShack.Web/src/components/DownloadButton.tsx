"use client";

import { useSyncExternalStore } from "react";
import { readUtm, withUtm } from "@/lib/attribution";
import { platforms, type Platform } from "@/lib/site";

// The device's own store when it has a listing (iPhone → App Store, Android → Google Play, Windows → Microsoft Store,
// Mac → Mac App Store), else the download section with every platform. Decided in the browser, so the static page
// first renders the fallback.
export function detect(): Platform["id"] | null {
  const ua = navigator.userAgent;
  if (/iPhone|iPad|iPod/i.test(ua) || (/Macintosh/.test(ua) && navigator.maxTouchPoints > 1)) return "ios";
  if (/Android/i.test(ua)) return "android";
  if (/Windows/i.test(ua)) return "windows";
  if (/Macintosh/i.test(ua)) return "mac";
  return null;
}

let storeUrl: string | null | undefined;
function getStoreUrl() {
  if (storeUrl === undefined) {
    const url = platforms.find((p) => p.id === detect())?.url;
    storeUrl = url ? withUtm(url, readUtm()) : null;
  }
  return storeUrl;
}
const subscribe = () => () => {};

export function DownloadButton({ label = "Get the game", className = "btn btn-primary" }: { label?: string; className?: string }) {
  const url = useSyncExternalStore(subscribe, getStoreUrl, () => null);
  return url ? (
    <a href={url} className={className} target="_blank" rel="noopener noreferrer">
      {label}
    </a>
  ) : (
    <a href="#download" className={className}>
      {label}
    </a>
  );
}
