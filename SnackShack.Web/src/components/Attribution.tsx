"use client";

import { usePathname } from "next/navigation";
import { useEffect } from "react";
import { readUtm, withUtm } from "@/lib/attribution";

// Mounted once in the layout: adds the visit's campaign to every store link on the page (the ones marked data-store),
// again after each client-side navigation.
export function Attribution() {
  const pathname = usePathname();
  useEffect(() => {
    const utm = readUtm();
    if (!Object.keys(utm).length) return;
    for (const a of document.querySelectorAll<HTMLAnchorElement>("a[data-store]")) a.href = withUtm(a.href, utm);
  }, [pathname]);
  return null;
}
