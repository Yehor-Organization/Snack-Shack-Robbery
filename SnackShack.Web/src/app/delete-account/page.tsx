import type { Metadata } from "next";
import Link from "next/link";
import { LegalPage } from "@/kit";
import { site } from "@/lib/site";

export const metadata: Metadata = {
  title: "Delete your account",
  description: "How to delete your Snack Shack Robbery account and the game saved with it.",
  alternates: { canonical: "/delete-account/" },
};

export default function DeleteAccountPage() {
  const email = site.contactEmail;
  return (
    <LegalPage title="Delete your account">
      <p className="updated">You can delete your Snack Shack Robbery account and its game at any time, in the game or by email.</p>

      <h2>In the game</h2>
      <ol>
        <li>
          Open <strong>Settings</strong>, from the title screen or the pause menu.
        </li>
        <li>
          Choose <strong>Account</strong>, then <strong>Delete account</strong>.
        </li>
        <li>
          Choose <strong>Delete</strong> to confirm. You need to be online.
        </li>
      </ol>
      <p>Your account and game are deleted from our server straight away. Nobody can bring them back.</p>

      <h2>Without the game</h2>
      <p>
        Email <a href={`mailto:${email}?subject=Delete%20my%20Snack%20Shack%20Robbery%20account`}>{email}</a> from the address you signed up with
        and ask us to delete your account. We&apos;ll do it within 30 days and confirm by email.
      </p>

      <h2>What is deleted</h2>
      <p>
        Your email address and password, your sign-in sessions, your progress (cash, sugar, jobs, and everything you own), the record of what you
        did in the game, and your ad rewards.
      </p>

      <h2>What we keep</h2>
      <ul>
        <li>
          Records of purchases, no longer linked to an account: the pack, the date and the store&apos;s identifiers. We need them for our accounts
          and for refunds.
        </li>
        <li>Server logs and error records, for a limited time, as the privacy policy describes.</li>
      </ul>
      <p className="callout">
        See also the <Link href="/privacy/">privacy policy</Link>.
      </p>
    </LegalPage>
  );
}
