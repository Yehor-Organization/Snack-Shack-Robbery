// Everything the site says about the game and where to get it. The address, email and store links are baked in at build
// time from NEXT_PUBLIC_* variables (the Publish Website workflow passes them); a platform without a link shows "Coming
// soon".
import { storePlatforms, type Platform, type SiteConfig } from "@/kit";

/** The privacy page and account deletion need a real address: a published build without one stops here. */
function needed(value: string | undefined, name: string, whileDeveloping: string): string {
  if (value) return value;
  if (process.env.NODE_ENV === "production") throw new Error(`${name} isn't set (see SnackShack.Web/.env.example).`);
  return whileDeveloping;
}

export const site = {
  name: "Snack Shack Robbery",
  tagline: "Steal every snack.",
  description:
    "A first-person stealth game about stealing snacks. Sneak past guards and cameras, stuff your pockets and make a ridiculous getaway in 50 jobs, from an old farm to a moon made of cheese.",
  url: needed(process.env.NEXT_PUBLIC_SITE_URL, "NEXT_PUBLIC_SITE_URL", "http://localhost:3000"),
  contactEmail: needed(process.env.NEXT_PUBLIC_CONTACT_EMAIL, "NEXT_PUBLIC_CONTACT_EMAIL", "support@example.com"),
  privacyUpdated: "24 December 2026",
  termsUpdated: "24 December 2026",
};

export const platforms: Platform[] = storePlatforms(["android", "ios", "mac", "windows"]);

export type { Platform };

/** Out somewhere yet? Until then the buttons don't promise a download. */
export const isOut = platforms.some((p) => p.url);

/** What the shared header, footer and store buttons (src/kit) show. */
export const siteConfig: SiteConfig = {
  name: site.name,
  logo: { src: "/logo.png", width: 32, height: 32 },
  nav: [
    { label: "The jobs", href: "/#jobs" },
    { label: "How it works", href: "/#how" },
    { label: "Questions", href: "/#faq" },
    { label: "Support", href: "/support/" },
  ],
  cta: { label: "Get the game", href: "/#download" },
  footer: [
    { label: "Privacy", href: "/privacy/" },
    { label: "Terms", href: "/terms/" },
    { label: "Delete account", href: "/delete-account/" },
    { label: "Support", href: "/support/" },
  ],
  contactEmail: site.contactEmail,
  platforms,
};
