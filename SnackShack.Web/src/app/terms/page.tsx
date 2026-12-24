import type { Metadata } from "next";
import Link from "next/link";
import { LegalPage } from "@/kit";
import { site } from "@/lib/site";

export const metadata: Metadata = {
  title: "Terms of use",
  description: "The terms for playing Snack Shack Robbery and using this website.",
  alternates: { canonical: "/terms/" },
};

export default function TermsPage() {
  const email = site.contactEmail;
  return (
    <LegalPage title="Terms of use" updated={site.termsUpdated}>
      <p>
        These terms apply to the game Snack Shack Robbery and this website. By playing the game you agree to them. If you don&apos;t, please
        don&apos;t play it.
      </p>

      <h2>It&apos;s only a game</h2>
      <p>The characters, places and robberies are made up. Please pay for your snacks in real life.</p>

      <h2>Your account</h2>
      <p>
        Use an email address that&apos;s yours and keep your password safe. You&apos;re responsible for what happens under your account. You can{" "}
        <Link href="/delete-account/">delete it</Link> at any time.
      </p>

      <h2>Cash, sugar and other things in the game</h2>
      <ul>
        <li>They exist only in the game. They have no value outside it and can&apos;t be sold, swapped or turned into real money.</li>
        <li>You get a personal licence to use them in the game while we run it. You don&apos;t own them.</li>
        <li>We may change prices, rewards and items to keep the game balanced.</li>
      </ul>

      <h2>Buying cash packs</h2>
      <ul>
        <li>
          Packs of in-game cash are optional. You buy them once each, they don&apos;t renew, and the store shows the price before you confirm.
        </li>
        <li>The App Store, Google Play or the Microsoft Store takes the payment and handles refunds, under its own rules.</li>
        <li>If a purchase is refunded, we may take back the cash it gave.</li>
        <li>If you&apos;re under the age of majority where you live, ask a parent or guardian first.</li>
      </ul>

      <h2>Play fair</h2>
      <p>
        Don&apos;t cheat, change the game to get an advantage, sell accounts, break into or overload our server, or use other people&apos;s
        accounts. We may limit or close accounts that do.
      </p>

      <h2>If you got the game from Apple&apos;s App Store</h2>
      <p>These terms are the licence agreement for the game on Apple devices, and also say:</p>
      <ul>
        <li>This agreement is between you and us, not Apple. We, not Apple, are responsible for the game and its content.</li>
        <li>
          You get a personal, non-transferable licence to use the game on Apple devices you own or control, as the App Store&apos;s Usage Rules
          allow, including Family Sharing.
        </li>
        <li>We provide maintenance and support for the game. Apple has no obligation to.</li>
        <li>
          If the game fails to meet a warranty that applies to it, you can tell Apple, and Apple will refund what you paid for the game, if
          anything. Apart from that, and to the extent the law allows, Apple has no warranty obligation for it.
        </li>
        <li>
          We, not Apple, handle claims about the game, including product liability, failing to meet legal requirements, consumer protection, privacy
          and intellectual property claims.
        </li>
        <li>
          You confirm you aren&apos;t in a country under a U.S. Government embargo or designated as supporting terrorism, and aren&apos;t on a U.S.
          Government list of prohibited or restricted parties.
        </li>
        <li>Follow any third-party terms that apply when you play, such as your mobile carrier&apos;s.</li>
        <li>Apple and its subsidiaries are third-party beneficiaries of this agreement and can enforce it against you once you accept it.</li>
      </ul>
      <p>If you got the game from Google Play or the Microsoft Store, that store&apos;s terms apply alongside these.</p>

      <h2>Your information</h2>
      <p>
        How we handle it is described in the <Link href="/privacy/">privacy policy</Link>.
      </p>

      <h2>Availability and liability</h2>
      <p>
        The game is provided &quot;as is&quot;. We work to keep it and its server running, but can&apos;t promise they will always be available or
        free of errors. We may change or stop the game. To the extent the law allows, we aren&apos;t liable for lost progress or other damage from
        playing it. Nothing in these terms limits the rights you have under consumer protection law.
      </p>

      <h2>Changes</h2>
      <p>If these terms change, the new version is posted here with a new date.</p>

      <h2>Contact</h2>
      <p>
        Questions: <a href={`mailto:${email}`}>{email}</a>.
      </p>
    </LegalPage>
  );
}
