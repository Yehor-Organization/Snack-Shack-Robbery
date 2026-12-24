import type { Metadata, Viewport } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Snack Shack Robbery admin",
  description: "Snack Shack Robbery's admin: players, purchases, ads, deployments, logs and server stats.",
  // Admins only: nothing here for search engines.
  robots: { index: false, follow: false },
};

export const viewport: Viewport = {
  themeColor: "#14100d",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
