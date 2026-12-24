import type { Metadata } from "next";
import Link from "next/link";
import { LegalPage } from "@/kit";
import { site } from "@/lib/site";

export const metadata: Metadata = {
  title: "Support",
  description: "Help with Snack Shack Robbery: signing in, saved games, sugar and purchases.",
  alternates: { canonical: "/support/" },
};

const topics = [
  {
    q: "I forgot my password",
    a: "On the sign-in screen choose Forgot password. We'll email you a six-digit code to set a new one. If it doesn't arrive, look in your spam folder.",
  },
  {
    q: "Is my game saved?",
    a: "Open Settings, then Account. It says \"Everything is saved online\" when it is. If you've been playing offline, connect to the internet and give it a moment. Don't sign out or uninstall the game before then.",
  },
  {
    q: "My game isn't on my other device",
    a: "Sign in with the same email address on both devices, and check under Settings › Account on the first one that everything is saved online.",
  },
  {
    q: "I've run out of sugar",
    a: "Every job takes one lump, and lost lumps come back with time. Get away cleanly and you get the lump back straight away.",
  },
  {
    q: "I bought cash and didn't get it",
    a: "Make sure you're online and signed in to the same account, then restart the game. If it's still missing, email us with the order number from your store receipt.",
  },
];

export default function SupportPage() {
  const email = site.contactEmail;
  return (
    <LegalPage title="Support">
      {topics.map((t) => (
        <section key={t.q}>
          <h2>{t.q}</h2>
          <p>{t.a}</p>
        </section>
      ))}

      <h2>Contact us</h2>
      <p>
        Email <a href={`mailto:${email}?subject=Snack%20Shack%20Robbery%20support`}>{email}</a>. Tell us your device (such as Pixel 8 or Windows
        11), which job you were on and what you were doing when it went wrong.
      </p>
      <p className="callout">
        Looking for your information? See the <Link href="/privacy/">privacy policy</Link> or{" "}
        <Link href="/delete-account/">delete your account</Link>.
      </p>
    </LegalPage>
  );
}
