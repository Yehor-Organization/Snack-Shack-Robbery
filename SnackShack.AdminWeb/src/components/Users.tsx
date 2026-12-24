"use client";

import { useEffect, useState } from "react";
import { format as f } from "@/kit";
import type { UserRow } from "@/lib/api";
import { Ago, Badges, Chips, Empty, Head, Status, useAdmin, useLoad } from "./ui";
import s from "@/kit/admin.module.css";

// What the API's filter parameter takes; see AdminUsersController.List.
const filters: [string, string | null][] = [
  ["All", null],
  ["New", "new"],
  ["Active", "active"],
  ["Inactive", "inactive"],
  ["Unverified", "unverified"],
  ["Paying", "paying"],
  ["Admins", "admins"],
  ["Disabled", "disabled"],
];

const filterNotes: Record<string, string> = {
  new: "joined in the last 7 days",
  active: "signed in in the last 7 days",
  inactive: "not signed in for 30 days",
  unverified: "email not confirmed yet",
  paying: "bought a cash pack",
  admins: "people with admin access",
  disabled: "can't sign in",
};

/** The most the API returns at once (AdminUsersController.ListLimit). */
const listLimit = 300;

const usersHref = (filter: string | null) => "#/users" + (filter ? `?filter=${filter}` : "");

/** Every account, newest first, searchable by email and filterable (as in Gym Book's admin). */
export function Users({ filter }: { filter: string | null }) {
  const { api, go } = useAdmin();
  const [typed, setTyped] = useState("");
  const [query, setQuery] = useState("");

  // Searches once typing pauses.
  useEffect(() => {
    const timer = setTimeout(() => setQuery(typed), 300);
    return () => clearTimeout(timer);
  }, [typed]);

  const { data, error, busy, reload } = useLoad(() => api.users(query, filter), `${query}|${filter}`);
  const narrowed = !!query.trim() || !!filter;
  const filterName = filters.find(([, v]) => v === filter)?.[0] ?? "All";
  const clear = () => {
    setTyped("");
    setQuery("");
  };

  return (
    <div className={s.stack}>
      <Head title="Players" caption="Every account. Open one to see its game and purchases, and to manage it." onRefresh={reload} />

      <div className={s.toolbar}>
        <div className={s.search}>
          <input
            className={s.input}
            type="search"
            placeholder="Search by email"
            aria-label="Search players"
            value={typed}
            onChange={(e) => setTyped(e.target.value)}
          />
          {typed && (
            <button type="button" className={s.searchClear} aria-label="Clear search" onClick={clear}>
              ×
            </button>
          )}
        </div>
      </div>
      <Chips options={filters} value={filter} onChange={(v) => go(usersHref(v))} />

      <Status busy={busy && !data} error={error} onRetry={reload} />
      {data && (
        <>
          <p className={s.caption}>
            {data.length >= listLimit
              ? `Showing the newest ${f.number(listLimit)}. Search or pick a filter to narrow it down.`
              : `${f.number(data.length)} ${data.length === 1 ? "player" : "players"}`}
            {filter && filterNotes[filter] ? ` · ${filterName}: ${filterNotes[filter]}` : ""}
            {query.trim() ? ` · matching “${query.trim()}”` : ""}
            {busy && " · updating…"}
          </p>
          {data.length === 0 ? (
            <div className={s.card} style={{ padding: 0 }}>
              <Empty
                title={narrowed ? "No players match" : "No players yet"}
                hint={narrowed ? "Check the spelling, or search for part of the email." : "Accounts show up here once people sign up in the game."}
              >
                {query.trim() && (
                  <button className={s.buttonQuiet} onClick={clear}>
                    Clear search
                  </button>
                )}
                {filter && (
                  <button className={s.buttonQuiet} onClick={() => go(usersHref(null))}>
                    Show all players
                  </button>
                )}
              </Empty>
            </div>
          ) : (
            <UserList users={data} />
          )}
        </>
      )}
    </div>
  );
}

function UserList({ users }: { users: UserRow[] }) {
  return (
    <div className={s.cardFlush}>
      {users.map((u) => (
        <a key={u.id} className={s.userRow} href={`#/user/${encodeURIComponent(u.id)}`}>
          <span className={s.avatar}>{f.initials(undefined, u.email)}</span>
          <span className={s.rowMain}>
            <span className={s.rowTitle}>{u.email}</span>
            <span className={s.userMeta}>
              <span>
                <Ago value={u.lastActiveAt} prefix="Active" />
              </span>
              <span>
                <Ago value={u.createdAt} prefix="Joined" />
              </span>
              {u.unlocked > 0 && (
                <span>
                  Job {u.unlocked} · {f.number(u.cash)} cash
                </span>
              )}
            </span>
          </span>
          <Badges user={u} />
        </a>
      ))}
    </div>
  );
}
