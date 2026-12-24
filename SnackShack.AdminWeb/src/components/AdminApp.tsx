"use client";

import { useMemo } from "react";
import { AccountScreen, AdminApp as KitAdminApp, bugSources, sharedScreens, type Screen } from "@/kit";
import { AdminApi } from "@/lib/api";
import { Overview } from "./Overview";
import { Purchases } from "./Purchases";
import { UserDetailScreen } from "./UserDetail";
import { Users } from "./Users";

// Snack Shack Robbery's admin web: the kit's shell (AppSkeleton/Web/admin: sign-in, menu, the screens every app has) with
// the game's own screens. Screens are picked by the part after # in the address: #/overview, #/users?filter=paying,
// #/user/<id>, #/purchases, #/deployments...; the first one the role can see opens at the start. Each shows only to roles
// allowed its permission (given in the Access tab).

const groups = ["Overview", "Players", "Support", "Money", "System"];

/** The phone's bottom bar: the screens opened most; More has the rest. */
const quick = ["overview", "users", "deployments", "bugs"];

/** Snack Shack Robbery's own tabs, for the Access screen's roles (the shared screens' names come with the kit). */
const tabNames = { overview: "Overview", users: "Players", players: "Players' games", purchases: "Purchases" };

const screens: Screen[] = [
  { id: "overview", title: "Overview", group: "Overview", icon: "dashboard", permission: "overview.view", render: () => <Overview /> },
  { id: "users", title: "Players", group: "Players", icon: "users", permission: "users.view", render: (r) => <Users filter={r.query.get("filter")} /> },
  { id: "user", title: "Player", permission: "users.view", menu: "users", icon: "user", render: (r) => <UserDetailScreen id={r.id ?? ""} key={r.id} /> },
  // Settings kept for an email whatever account has it (the stores' review accounts): verified, roles, disabled.
  sharedScreens.emailRules("Players"),
  // Every crash and error from the app, the server and this admin web, one report per distinct error (as in Gym Book).
  sharedScreens.bugs("Support", {
    sources: [...bugSources, ["Windows", "windows"], ["Mac", "macos"]],
  }),
  // The company's shared mailboxes (IMAP and SMTP), read and sent from here.
  sharedScreens.mail("Support"),
  // Costs and earnings entered by hand, month by month .
  { id: "purchases", title: "Purchases", group: "Money", icon: "money", permission: "purchases.view", render: () => <Purchases /> },
  sharedScreens.finances("Money"),
  sharedScreens.deployments(),
  sharedScreens.logs(),
  sharedScreens.stats(),
  // Sugar, money, prices, cash packs and ads. The API's GET/PUT api/admin/config.
  sharedScreens.settings("System", {
    resetNote: "Sugar, money and prices go back to the game's own, ads and cash packs go off, and the ad units are cleared.",
  }),
  sharedScreens.access("System", { tabNames }),
  // Your own account: its password (change it, or reset it with an emailed code).
  { id: "account", title: "Account", permission: null, icon: "account", render: () => <AccountScreen /> },
];

const brand = {
  // The game's icon, on its own.
  logo: "/icon.png",
  logoWidth: 112,
  logoHeight: 112,
  logoTile: false,
  tagline: "The office behind the robberies.",
  points: ["Players, their loot and purchases", "Sugar, prices and ads", "Bugs, mail, logs and publishing"],
};

export function AdminApp() {
  const client = useMemo(() => new AdminApi(), []);
  return <KitAdminApp client={client} screens={screens} groups={groups} brand={brand} quick={quick} />;
}
