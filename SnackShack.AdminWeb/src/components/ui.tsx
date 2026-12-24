"use client";

// The kit's widgets (AppSkeleton/Web/admin/ui.tsx, in src/kit), with useAdmin typed for Snack Shack Robbery's own client.

import { useAdmin as useKitAdmin } from "@/kit";
import type { AdminApi, UserRow } from "@/lib/api";
import s from "@/kit/admin.module.css";

export { Ago, Chips, Empty, Head, Info, Section, smallButton, Status, Tiles, useAct, useLoad } from "@/kit";
export type Admin = import("@/kit").Admin<AdminApi>;

/** The screen's admin, with Snack Shack Robbery's own calls. */
export const useAdmin = () => useKitAdmin<AdminApi>();

/** The user's labels: roles, disabled or locked out, unverified, paying, external sign-ins. */
export function Badges({ user }: { user: UserRow }) {
  const badges: [string, string][] = [];
  for (const role of user.roles) badges.push([role, s.badgeAccent]);
  if (user.disabled) badges.push(["Disabled", s.badgeDanger]);
  else if (user.lockedOut) badges.push(["Locked out", s.badgeWarning]);
  if (!user.emailVerified) badges.push(["Unverified", s.badgeWarning]);
  if (user.paying) badges.push(["Paying", s.badgeSuccess]);
  for (const login of user.logins) badges.push([login, s.badge]);
  if (badges.length === 0) return null;
  return (
    <div className={s.badges}>
      {badges.map(([text, className]) => (
        <span key={text} className={className}>
          {text}
        </span>
      ))}
    </div>
  );
}
