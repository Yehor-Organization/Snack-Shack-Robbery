// The web admin's side of the API's api/admin endpoints. Signing in, the session and the shared screens' calls (logs,
// stats, deployments, access) are the kit's (AppSkeleton/Web/admin, src/kit); this adds Snack Shack Robbery's own. Accounts
// are made here (Create account) and signed in with email and password, as in Gym Book (the kit's identityAuth); an
// account gets in once it has a role, which the first SuperAdmins get from the API's Admin__BootstrapEmails. The API's
// address is baked in at build time (NEXT_PUBLIC_API_URL), and the API must allow this site's origin
// (Cors__AllowedOrigins).

import { AdminClient, identityAuth } from "@/kit";

// "api.example.com" without https:// would be taken as a path on this site (and 404), so it's added when missing.
const rawApiUrl = (process.env.NEXT_PUBLIC_API_URL || "").trim().replace(/\/+$/, "");
export const apiUrl = rawApiUrl && !/^https?:\/\//i.test(rawApiUrl) ? `https://${rawApiUrl}` : rawApiUrl;

/** GET overview (AdminOverview). */
export type Overview = {
  accounts: number;
  newThisWeek: number;
  activeToday: number;
  activeThisWeek: number;
  jobsToday: number;
  adsToday: number;
  packsThisMonth: number;
  googlePlay: boolean;
  appStore: boolean;
  microsoftStore: boolean;
  jobs: { scene: string; started: number; passed: number }[];
};

/** One account in Players (AdminUserRow). unlocked: how many jobs are open; 0 before the game first synced. */
export type UserRow = {
  id: string;
  email: string;
  createdAt: string;
  emailVerified: boolean;
  disabled: boolean;
  lockedOut: boolean;
  cash: number;
  unlocked: number;
  paying: boolean;
  roles: string[];
  /** External sign-ins: Google, Apple, Microsoft. */
  logins: string[];
  lastActiveAt: string | null;
};

export type PurchaseRow = {
  id: string;
  userId: string | null;
  email: string | null;
  store: string;
  productId: string;
  orderId: string | null;
  cash: number;
  test: boolean;
  at: string;
  refundedAt: string | null;
};

/** A player's game as the server has it (PlayerState). */
export type Game = { cash: number; unlocked: number; sugar: number; arcadeBest: number; owned: string[]; worn: string[] };

/** A player's page (AdminUserDetail). */
export type UserDetail = {
  user: UserRow;
  hasPassword: boolean;
  activeSessions: number;
  isSelf: boolean;
  game: Game | null;
  platform: string;
  appVersion: string;
  syncedAt: string | null;
  grants: { source: string; cash: number; sugar: number; note: string; at: string }[];
  purchases: PurchaseRow[];
  ops: { kind: string; target: string; amount: number; at: string; error: string | null }[];
  pieces: { id: string; name: string; slot: string }[];
};

export class AdminApi extends AdminClient {
  constructor() {
    super({
      appName: "Snack Shack Robbery",
      apiUrl,
      adminPath: "api/admin",
      storageKey: "snackshackrobbery.admin",
      // Accounts have no usernames: Create account asks for an email and a password only.
      auth: { ...identityAuth(apiUrl), usernames: false },
      // Roles with permissions (GET api/admin/me), given in the Access tab.
      permissions: true,
      // This site's own errors go to the API's error reports (the Bugs screen's "Admin web"), as the app's crashes do.
      errorsPath: "api/errors",
    });
  }

  overview = () => this.get<Overview>(this.admin("overview"));
  purchases = () => this.get<PurchaseRow[]>(this.admin("purchases"));

  // ---- Users (AdminUsersController) ----

  users = (q: string, filter: string | null) => {
    const params = new URLSearchParams();
    if (q.trim()) params.set("q", q.trim());
    if (filter) params.set("filter", filter);
    return this.get<UserRow[]>(this.admin(`users?${params}`));
  };
  user = (id: string) => this.get<UserDetail>(this.admin(`users/${encodeURIComponent(id)}`));
  setDisabled = (id: string, disabled: boolean) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/disabled`), { disabled });
  setEmailVerified = (id: string, verified: boolean) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/email-verified`), { verified });
  signOutEverywhere = (id: string) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/sign-out`));
  give = (id: string, cash: number, sugar: number, note: string) =>
    this.send("POST", this.admin(`users/${encodeURIComponent(id)}/give`), { cash, sugar, note });
  setPiece = (id: string, piece: string, owned: boolean) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/piece`), { piece, owned });
  resetGame = (id: string) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/reset`));
  sendPasswordReset = (id: string) => this.send("POST", this.admin(`users/${encodeURIComponent(id)}/password-reset-email`));
  deleteUser = (id: string) => this.send("DELETE", this.admin(`users/${encodeURIComponent(id)}`));
}
