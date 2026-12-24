import type { Metadata, Viewport } from "next";
import localFont from "next/font/local";
import { Attribution } from "@/components/Attribution";
import { Footer, Header } from "@/kit";
import { platforms, site, siteConfig } from "@/lib/site";
import "@/kit/site.css";
import "./globals.css";

const openSans = localFont({
  src: [
    { path: "../fonts/OpenSans-Regular.ttf", weight: "400", style: "normal" },
    { path: "../fonts/OpenSans-Semibold.ttf", weight: "600", style: "normal" },
  ],
  variable: "--font-open-sans",
  display: "swap",
});

// The game's own title font (Assets/Fonts, made by ArtSource/UI/make_font.py).
const snack = localFont({ src: "../fonts/SnackCut.ttf", variable: "--font-snack", display: "swap" });

export const metadata: Metadata = {
  metadataBase: new URL(site.url),
  title: { default: `${site.name} - a stealth game about stealing snacks`, template: `%s | ${site.name}` },
  description: site.description,
  openGraph: {
    title: `${site.name}: ${site.tagline}`,
    description: site.description,
    siteName: site.name,
    type: "website",
    images: [{ url: "/og.png", width: 1200, height: 630, alt: `${site.name}: ${site.tagline}` }],
  },
  twitter: { card: "summary_large_image", title: `${site.name}: ${site.tagline}`, description: site.description, images: ["/og.png"] },
};

export const viewport: Viewport = { themeColor: "#14100d" };

const gameJsonLd = {
  "@context": "https://schema.org",
  "@type": "VideoGame",
  name: site.name,
  description: site.description,
  url: site.url,
  genre: "Stealth",
  playMode: "SinglePlayer",
  sameAs: platforms.flatMap((p) => p.url ?? []),
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="en" className={`${openSans.variable} ${snack.variable}`}>
      <body>
        <Header site={siteConfig} />
        <main>{children}</main>
        <Footer site={siteConfig} />
        <Attribution />
        <script type="application/ld+json" dangerouslySetInnerHTML={{ __html: JSON.stringify(gameJsonLd) }} />
      </body>
    </html>
  );
}
