"use client";

import { useState, type ReactNode } from "react";
import { format as f, Icon, RolePicker, SuperAdminRole } from "@/kit";
import type { UserDetail } from "@/lib/api";
import { PurchaseList } from "./Purchases";
import { Ago, Badges, Info, Section, smallButton, Status, useAct, useAdmin, useLoad } from "./ui";
import s from "@/kit/admin.module.css";

const sources: Record<string, string> = { ad: "Watched an ad", purchase: "Cash pack", refund: "Refund", admin: "Given by an admin" };

const did: Record<string, string> = { start: "Started job", spend: "Paid a bribe of", pass: "Got away with job", buy: "Bought", wear: "Put on", takeoff: "Took off", arcade: "Arcade score", import: "Brought in old progress" };

const signed = (n: number, what: string) => (n === 0 ? null : `${n > 0 ? "+" : "−"}${f.number(Math.abs(n))} ${what}`);

/** An account's page (#/user/<id>): its game, what it bought, and what an admin can do about it. */
export function UserDetailScreen({ id }: { id: string }) {
  const { api } = useAdmin();
  const { data: d, error, busy, reload } = useLoad(() => api.user(id), id);

  return (
    <div className={s.stack}>
      <a href="#/users" className={s.backLink}>
        <Icon name="back" size={16} />
        All players
      </a>
      <Status busy={busy && !d} error={error} onRetry={reload} />
      {d && <Detail d={d} reload={reload} />}
    </div>
  );
}

function Detail({ d, reload }: { d: UserDetail; reload: () => void }) {
  const { api, toast } = useAdmin();
  const { act, working } = useAct(reload);
  const u = d.user;
  const isSelf = d.isSelf;
  // Another admin's account takes a SuperAdmin (the API's rule); then each action its own permission.
  const canTouch = !isSelf && (u.roles.length === 0 || api.isSuperAdmin);
  const canAct = canTouch && api.can("users.manage");
  const canEdit = api.can("players.edit") && (isSelf || canTouch);
  const note = isSelf
    ? "This is your account. You can only change your own game here."
    : !canTouch
      ? "Only a SuperAdmin can change another admin's account."
      : null;

  async function copy(text: string) {
    try {
      await navigator.clipboard.writeText(text);
      toast("Email copied");
    } catch {
      window.prompt("Copy the email:", text);
    }
  }

  return (
    <>
      <div className={s.head} style={{ flexWrap: "wrap" }}>
        <div style={{ display: "flex", gap: 14, alignItems: "center", minWidth: 0 }}>
          <span className={s.avatarLarge}>{f.initials(undefined, u.email)}</span>
          <div style={{ minWidth: 0, display: "flex", flexDirection: "column", gap: 4 }}>
            <h1 className={s.title} style={{ overflowWrap: "anywhere" }}>
              {u.email}
            </h1>
            <p className={s.caption}>
              Joined {f.date(u.createdAt)} · <Ago value={u.lastActiveAt} prefix="active" />
            </p>
            <Badges user={u} />
          </div>
        </div>
        <div className={s.headActions}>
          <a className={s.buttonQuiet} href={`mailto:${u.email}`}>
            Email
          </a>
          <button className={s.buttonQuiet} onClick={() => copy(u.email)}>
            Copy email
          </button>
          <button className={s.refresh} onClick={reload} aria-label="Refresh" title="Load this page again">
            <Icon name="refresh" size={18} />
            <span>Refresh</span>
          </button>
        </div>
      </div>
      {note && <p className={s.caption}>{note}</p>}

      <Section title="Account" />
      <div className={s.card}>
        <Info
          rows={[
            ["Email", u.emailVerified ? "Verified" : "Not verified"],
            ["Signs in with", [d.hasPassword ? "Password" : null, ...u.logins].filter(Boolean).join(", ") || "—"],
            ["Signed in on", `${f.number(d.activeSessions)} ${d.activeSessions === 1 ? "device" : "devices"}`],
            ["Admin roles", u.roles.join(" + ") || "None"],
          ]}
        />
      </div>

      <Section title="Game" note={d.syncedAt ? `Last changed ${f.ago(d.syncedAt)}${d.platform ? ` · ${d.platform} ${d.appVersion}` : ""}` : undefined} />
      <div className={s.card}>
        {d.game ? (
          <Info
            rows={[
              ["Cash", f.number(d.game.cash)],
              ["Sugar", f.number(d.game.sugar)],
              ["Jobs open", f.number(d.game.unlocked)],
              ["Arcade best", f.number(d.game.arcadeBest)],
              ["Has", d.game.owned.map((id) => pieceName(d, id) + (d.game?.worn.includes(id) ? " (on)" : "")).join(", ") || "Nothing yet"],
            ]}
          />
        ) : (
          <p className={s.caption}>Hasn&apos;t played while signed in yet.</p>
        )}
      </div>

      <Section title="Purchases" />
      <PurchaseList rows={d.purchases} />

      {d.grants.length > 0 && (
        <>
          <Section title="Given" note="Cash and sugar that didn't come from playing, newest first." />
          <div className={s.cardFlush}>
            {d.grants.map((g, i) => (
              <div key={i} className={s.row}>
                <span className={s.rowMain}>
                  <span className={s.rowTitle}>{sources[g.source] ?? g.source}</span>
                  <span className={s.small}>
                    {f.ago(g.at)}
                    {g.note ? ` · ${g.note}` : ""}
                  </span>
                </span>
                <span className={s.badge}>{[signed(g.cash, "cash"), signed(g.sugar, "sugar")].filter(Boolean).join(", ") || "Nothing"}</span>
              </div>
            ))}
          </div>
        </>
      )}

      {d.ops.length > 0 && (
        <>
          <Section title="Did" note="The last 50 things the game sent, newest first." />
          <div className={s.cardFlush}>
            {d.ops.map((o, i) => (
              <div key={i} className={s.row}>
                <span className={s.rowMain}>
                  <span className={s.rowTitle}>
                    {did[o.kind] ?? o.kind} {o.kind === "start" || o.kind === "pass" ? o.amount + 1 : o.kind === "arcade" || o.kind === "spend" ? f.number(o.amount) : o.target && pieceName(d, o.target)}
                  </span>
                  <span className={s.small}>
                    {f.ago(o.at)}
                    {o.error ? ` · refused: ${o.error}` : ""}
                  </span>
                </span>
              </div>
            ))}
          </div>
        </>
      )}

      {(canEdit || canAct) && (
        <>
          <Section title="Manage" note="The game shows changes the next time it's online." />
          <div className={s.cardFlush}>
            <div className={s.actionList}>
              {canEdit && <GiveAction d={d} reload={reload} />}
              {canEdit && <PieceAction d={d} reload={reload} />}
              {canAct && (
                <>
                  <Action
                    title="Sign out everywhere"
                    detail={`Ends all ${f.number(d.activeSessions)} signed-in ${d.activeSessions === 1 ? "session" : "sessions"}. They can sign in again.`}
                  >
                    <button
                      className={s.buttonQuiet}
                      style={smallButton}
                      disabled={working}
                      onClick={() =>
                        act(() => api.signOutEverywhere(u.id), {
                          confirm: `Sign ${u.email} out everywhere? Every device signed in is signed out within a few minutes.`,
                          confirmLabel: "Sign out",
                          done: "Signed out everywhere",
                        })
                      }
                    >
                      Sign out
                    </button>
                  </Action>
                  <Action
                    title="Email verification"
                    detail={u.emailVerified ? "Verified. Marking it unverified makes them enter an emailed code again." : "Not verified. Marking it verified skips the emailed code."}
                  >
                    <button
                      className={s.buttonQuiet}
                      style={smallButton}
                      disabled={working}
                      onClick={() =>
                        act(() => api.setEmailVerified(u.id, !u.emailVerified), {
                          confirm: u.emailVerified ? `Mark ${u.email} unverified?` : `Mark ${u.email} verified?`,
                          confirmLabel: u.emailVerified ? "Mark unverified" : "Mark verified",
                          done: u.emailVerified ? "Marked unverified" : "Marked verified",
                        })
                      }
                    >
                      {u.emailVerified ? "Mark unverified" : "Mark verified"}
                    </button>
                  </Action>
                  <Action
                    title="Password"
                    detail={d.hasPassword ? "Emails them a code to choose a new password in the game." : "No password on this account: they sign in with Google, Apple or Microsoft."}
                  >
                    {d.hasPassword && (
                      <button
                        className={s.buttonQuiet}
                        style={smallButton}
                        disabled={working}
                        onClick={() =>
                          act(() => api.sendPasswordReset(u.id), {
                            confirm: `Send ${u.email} a password reset? They get an email with a code to choose a new password in the game.`,
                            confirmLabel: "Send",
                            done: "Email sent",
                          })
                        }
                      >
                        Send password reset
                      </button>
                    )}
                  </Action>
                  {api.can("access.manage") && <RoleAction d={d} reload={reload} />}
                </>
              )}
            </div>
          </div>
        </>
      )}

      {(canEdit || (canTouch && (canAct || api.can("users.delete")))) && (
        <>
          <Section title="Danger zone" />
          <div className={s.cardFlush}>
            <div className={s.actionList}>
              {canAct && (
                <Action title={u.disabled ? "Enable account" : "Disable account"} detail={u.disabled ? "Lets them sign in again." : "Signs them out everywhere and keeps them out until it's enabled again."}>
                  {u.disabled ? (
                    <button className={s.buttonQuiet} style={smallButton} disabled={working} onClick={() => act(() => api.setDisabled(u.id, false), { done: "Account enabled" })}>
                      Enable
                    </button>
                  ) : (
                    <button
                      className={s.buttonDangerQuiet}
                      style={smallButton}
                      disabled={working}
                      onClick={() =>
                        act(() => api.setDisabled(u.id, true), {
                          confirm: `Disable ${u.email}? They're signed out everywhere and can't sign in until it's enabled again.`,
                          confirmLabel: "Disable",
                          danger: true,
                          done: "Account disabled",
                        })
                      }
                    >
                      Disable
                    </button>
                  )}
                </Action>
              )}
              {canEdit && (
                <Action title="Start over" detail="Their game goes back to the beginning, with what they bought for real money too. It can't be undone." danger>
                  <button
                    className={s.buttonDangerQuiet}
                    style={smallButton}
                    disabled={working}
                    onClick={() =>
                      act(() => api.resetGame(u.id), {
                        confirm: `Start ${u.email}'s game over? All cash, jobs and things to wear are lost, bought ones too. It can't be undone.`,
                        confirmLabel: "Start over",
                        danger: true,
                        done: "Game started over",
                      })
                    }
                  >
                    Start over
                  </button>
                </Action>
              )}
              {canTouch && api.can("users.delete") && <DeleteAction d={d} />}
            </div>
          </div>
        </>
      )}
    </>
  );
}

/** One thing an admin can do: what it is, what it does, its button, and a panel under it while it's open. */
function Action({ title, detail, danger, children, panel }: { title: string; detail: ReactNode; danger?: boolean; children?: ReactNode; panel?: ReactNode }) {
  return (
    <div className={s.action}>
      <span className={s.rowMain}>
        <span className={danger ? `${s.rowTitle} ${s.rowDanger}` : s.rowTitle}>{title}</span>
        <span className={s.small}>{detail}</span>
      </span>
      {children}
      {panel && <div className={s.actionPanel}>{panel}</div>}
    </div>
  );
}

const pieceName = (d: UserDetail, id: string) => d.pieces.find((p) => p.id === id)?.name ?? id;

/** Give cash and sugar, or take them back with a minus. */
function GiveAction({ d, reload }: { d: UserDetail; reload: () => void }) {
  const { api } = useAdmin();
  const { act, working } = useAct(reload);
  const [open, setOpen] = useState(false);
  const [cash, setCash] = useState("");
  const [sugar, setSugar] = useState("");
  const [note, setNote] = useState("");
  const whole = (text: string) => /^-?\d*$/.test(text.trim());
  const amounts = [Number(cash) || 0, Number(sugar) || 0] as const;
  const fine = whole(cash) && whole(sugar) && (amounts[0] !== 0 || amounts[1] !== 0);

  async function give() {
    if (await act(() => api.give(d.user.id, amounts[0], amounts[1], note), { done: "Given" })) {
      setOpen(false);
      setCash("");
      setSugar("");
      setNote("");
    }
  }

  return (
    <Action
      title="Cash and sugar"
      detail="Give some, or take some back with a minus."
      panel={
        open && (
          <div className={s.chips} style={{ alignItems: "center" }}>
            <input className={s.input} style={{ width: 110 }} inputMode="numeric" placeholder="Cash" aria-label="Cash" value={cash} onChange={(e) => setCash(e.target.value)} />
            <input className={s.input} style={{ width: 110 }} inputMode="numeric" placeholder="Sugar" aria-label="Sugar" value={sugar} onChange={(e) => setSugar(e.target.value)} />
            <input className={s.input} style={{ width: 220 }} placeholder="Why (only admins see it)" aria-label="Why" maxLength={300} value={note} onChange={(e) => setNote(e.target.value)} />
            <button className={s.button} style={smallButton} disabled={!fine || working} onClick={give}>
              Give
            </button>
          </div>
        )
      }
    >
      <button className={s.buttonQuiet} style={smallButton} onClick={() => setOpen(!open)}>
        {open ? "Cancel" : "Give"}
      </button>
    </Action>
  );
}

/** Give or take one thing to wear or use. */
function PieceAction({ d, reload }: { d: UserDetail; reload: () => void }) {
  const { api } = useAdmin();
  const { act, working } = useAct(reload);
  const [piece, setPiece] = useState(d.pieces[0]?.id ?? "");
  const has = d.game?.owned.includes(piece) ?? false;
  return (
    <Action title="Things to wear and use" detail="Give one, or take it back.">
      <select className={s.input} style={{ width: "auto", padding: "6px 10px" }} aria-label="Thing" value={piece} onChange={(e) => setPiece(e.target.value)}>
        {d.pieces.map((p) => (
          <option key={p.id} value={p.id}>
            {p.slot}: {p.name}
          </option>
        ))}
      </select>
      <button
        className={has ? s.buttonDangerQuiet : s.buttonQuiet}
        style={smallButton}
        disabled={working || !piece}
        onClick={() => act(() => api.setPiece(d.user.id, piece, !has), { done: has ? "Taken back" : "Given" })}
      >
        {has ? "Take back" : "Give"}
      </button>
    </Action>
  );
}

/** With Manage admin access: the account's web admin roles (any number of the Access tab's roles), or none. */
function RoleAction({ d, reload }: { d: UserDetail; reload: () => void }) {
  const { api } = useAdmin();
  const loaded = useLoad(() => api.roles(), "roles");
  const u = d.user;
  const [open, setOpen] = useState(false);
  if (u.roles.includes(SuperAdminRole) && !api.isSuperAdmin) return null;

  return (
    <Action
      title={u.roles.length > 1 ? "Roles" : "Role"}
      detail={u.roles.join(" + ") || "Regular user"}
      panel={
        open &&
        loaded.data && (
          <RolePicker
            key={u.roles.join("|")}
            id={u.id}
            email={u.email}
            current={u.roles}
            roles={loaded.data.roles}
            onSaved={() => {
              setOpen(false);
              reload();
            }}
          />
        )
      }
    >
      <button className={s.buttonQuiet} style={smallButton} onClick={() => setOpen(!open)}>
        {open ? "Cancel" : "Change roles"}
      </button>
    </Action>
  );
}

/** With Delete users: deletes the account and its game for good, once its email is typed in. */
function DeleteAction({ d }: { d: UserDetail }) {
  const { api, go } = useAdmin();
  const { act, working } = useAct();
  const u = d.user;
  const [open, setOpen] = useState(false);
  const [typed, setTyped] = useState("");
  const matches = typed.trim().toLowerCase() === u.email.toLowerCase();

  async function remove() {
    if (await act(() => api.deleteUser(u.id), { done: "Account deleted" })) go("#/users");
  }

  return (
    <Action
      title="Delete account"
      detail="Removes the account and its game for good. It can't be undone."
      danger
      panel={
        open && (
          <>
            <label className={s.field}>
              <span className={s.small}>
                Type <strong>{u.email}</strong> to confirm
              </span>
              <input className={s.input} value={typed} onChange={(e) => setTyped(e.target.value)} autoComplete="off" spellCheck={false} autoFocus />
            </label>
            <div className={s.chips}>
              <button className={s.buttonDanger} style={smallButton} disabled={!matches || working} onClick={remove}>
                {working ? "Deleting…" : "Delete for good"}
              </button>
            </div>
          </>
        )
      }
    >
      <button
        className={open ? s.buttonQuiet : s.buttonDangerQuiet}
        style={smallButton}
        onClick={() => {
          setTyped("");
          setOpen(!open);
        }}
      >
        {open ? "Cancel" : "Delete…"}
      </button>
    </Action>
  );
}
