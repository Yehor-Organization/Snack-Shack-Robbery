"use client";

import { format as f } from "@/kit";
import type { PurchaseRow } from "@/lib/api";
import { Empty, Head, Status, useAdmin, useLoad } from "./ui";
import s from "@/kit/admin.module.css";

const stores: Record<string, string> = { GooglePlay: "Google Play", AppStore: "App Store", MicrosoftStore: "Microsoft Store" };

/** The latest cash packs, from every store. */
export function Purchases() {
  const { api } = useAdmin();
  const { data, error, busy, reload } = useLoad(() => api.purchases(), "purchases");
  return (
    <div className={s.stack}>
      <Head title="Purchases" caption="The latest 300 cash packs, confirmed by their store. What was paid is in each store's own reports." onRefresh={reload} />
      <Status busy={busy && !data} error={error} onRetry={reload} />
      {data && <PurchaseList rows={data} withPlayer />}
    </div>
  );
}

export function PurchaseList({ rows, withPlayer }: { rows: PurchaseRow[]; withPlayer?: boolean }) {
  if (rows.length === 0)
    return (
      <div className={s.card} style={{ padding: 0 }}>
        <Empty title="No purchases" hint="Cash packs show here once a store confirms them." />
      </div>
    );
  return (
    <div className={s.cardFlush}>
      {rows.map((p) => (
        <div key={p.id} className={s.row}>
          <span className={s.rowMain}>
            <span className={s.rowTitle}>
              {f.number(p.cash)} cash · {stores[p.store] ?? p.store}
            </span>
            <span className={s.small}>
              {f.date(p.at)}
              {p.orderId ? ` · ${p.orderId}` : ""}
              {withPlayer && (p.userId ? <> · <a href={`#/user/${encodeURIComponent(p.userId)}`}>{p.email ?? "player"}</a></> : " · deleted account")}
            </span>
          </span>
          {p.test && <span className={s.badge}>Test</span>}
          <span className={p.refundedAt ? s.badgeWarning : s.badgeSuccess}>{p.refundedAt ? `Refunded ${f.date(p.refundedAt)}` : "Paid"}</span>
        </div>
      ))}
    </div>
  );
}
