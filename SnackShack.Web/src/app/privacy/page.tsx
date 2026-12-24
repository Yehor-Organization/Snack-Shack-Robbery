import type { Metadata } from "next";
import Link from "next/link";
import { LegalPage } from "@/kit";
import { site } from "@/lib/site";

export const metadata: Metadata = {
  title: "Privacy policy",
  description: "What Snack Shack Robbery collects, how it's used and who it's shared with.",
  alternates: { canonical: "/privacy/" },
};

// Keep this true to what the game and its server do: SnackShack.Api/Data (what's stored), AccountController.Delete (what
// goes with an account), Assets/Scripts/Ads.cs (ads). Change privacyUpdated in lib/site.ts with it.
export default function PrivacyPage() {
  const email = site.contactEmail;
  return (
    <LegalPage title="Privacy policy" updated={site.privacyUpdated}>
      <p>
        This policy explains what the game Snack Shack Robbery (&quot;the game&quot;, &quot;we&quot;) and this website collect, how it&apos;s
        used and who it&apos;s shared with. The game saves your progress to an account, so you don&apos;t lose it when you change devices. It&apos;s
        also kept on your device, so you can play without a connection.
      </p>

      <h2>Your account</h2>
      <ul>
        <li>
          <strong>Email and password:</strong> your email address, whether it has been verified, and when the account was made. Your password is
          stored only as a secure hash, never in readable form.
        </li>
        <li>
          <strong>Signing in with Google, Apple or Microsoft,</strong> where it&apos;s offered: we receive your email address and an account ID
          from them, and keep those.
        </li>
        <li>
          <strong>Sign-in sessions:</strong> tokens that keep you signed in on each device. Our server stores them only as hashes.
        </li>
      </ul>

      <h2>Your game</h2>
      <p>
        We store your progress: cash, sugar, the jobs you&apos;ve done, what you own and wear, and a record of the things you do that change
        those, such as finishing a job or buying a hat, with the time. We also store the platform and game version you play on. This saves your
        game, keeps your devices in step and prevents cheating.
      </p>

      <h2>Purchases</h2>
      <p>
        If you buy a pack of in-game cash, the App Store, Google Play or the Microsoft Store handles the payment. We never see your payment
        details. So that a purchase goes to the right account, the game gives the store an identifier for your account that doesn&apos;t say who
        you are. Our server checks the purchase with the store and keeps which pack it was, the store&apos;s identifiers for it, when it was bought
        and whether it was refunded.
      </p>

      <h2>Ads</h2>
      <p>
        Some versions of the game for Android, iPhone and iPad may offer ads that you can choose to watch for a reward in the game. They come from
        Google AdMob. In those versions, AdMob may collect your device&apos;s advertising ID, your IP address and the approximate location worked
        out from it, information about your device and the game, and how you interact with ads. It uses this to show and measure ads and to prevent
        fraud. See{" "}
        <a href="https://policies.google.com/technologies/partner-sites" rel="noopener" target="_blank">
          how Google uses information from apps that use its services
        </a>
        .
      </p>
      <p>
        When you finish an ad, AdMob tells our server with a one-time code from the game. We keep a record of the reward and when you got it. We
        don&apos;t give AdMob your email address or your progress. You can reset or delete the advertising ID in your Android settings. On iPhone
        and iPad, tracking is controlled in Settings › Privacy &amp; Security › Tracking.
      </p>

      <h2>Technical information</h2>
      <ul>
        <li>
          <strong>Server logs:</strong> our server may record IP addresses, request times and account IDs, to keep the service secure, limit abuse
          and fix problems.
        </li>
        <li>
          <strong>Errors:</strong> when something goes wrong, we may record what failed, with the account ID or a random device ID, the game version
          and the type of device. Each record is kept for up to 30 days. A summary of the problem may be kept longer.
        </li>
        <li>
          <strong>Unity:</strong> the game is made with the Unity engine, which may send Unity basic information about your device, such as its model
          and operating system. See{" "}
          <a href="https://unity.com/legal/privacy-policy" rel="noopener" target="_blank">
            Unity&apos;s privacy policy
          </a>
          .
        </li>
      </ul>

      <h2>This website</h2>
      <p>
        This website has no accounts, ads, analytics or cookies. If you arrive from a link with campaign details in its address, your browser
        remembers them until you close the tab and adds them to the links to the stores, so the store can tell us which campaign worked.
      </p>

      <h2>Emails</h2>
      <p>
        We email you codes to verify your address or reset your password. Our email provider receives your address and the message to deliver it.
        If you write to us, we keep the conversation so we can help you.
      </p>

      <h2>How we use it, and who can see it</h2>
      <p>
        We use this information to run the game: signing you in, saving your progress, giving you what you buy, helping you when you write to us,
        and keeping the service secure and fair. We don&apos;t sell it.
      </p>
      <p>
        It&apos;s stored on a server we operate. Our team can see your email address, progress, purchases and ad rewards in our admin tools, and
        uses them only to run the game and help you. Apart from the services named on this page, we share it only with the hosting provider that
        runs our server for us, or if the law requires it.
      </p>

      <h2>Security</h2>
      <p>The game and our server talk over an encrypted connection (HTTPS), and only your signed-in account can load your game.</p>

      <h2>Keeping and deleting it</h2>
      <p>
        We keep your account and game while the account exists. You can delete them at any time in the game, or by email:{" "}
        <Link href="/delete-account/">here&apos;s how, and what is deleted</Link>. You can also ask us for a copy of your information or to correct
        it, by email. Depending on where you live, you may have more rights over it, including complaining to your data protection authority.
      </p>

      <h2>Children</h2>
      <p>
        The game is not directed at children under 13, and we don&apos;t knowingly collect their information. If you think a child has given us
        some, email us and we&apos;ll delete it.
      </p>

      <h2>Changes</h2>
      <p>If this policy changes, the new version is posted here with a new date.</p>

      <h2>Contact</h2>
      <p>
        Questions about this policy or your information: <a href={`mailto:${email}`}>{email}</a>.
      </p>
    </LegalPage>
  );
}
