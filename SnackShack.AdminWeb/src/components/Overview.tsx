"use client";

import { format as f } from "@/kit";
import { Head, Section, Status, Tiles, useAdmin, useLoad } from "./ui";
import s from "@/kit/admin.module.css";

/** The game at a glance: who plays, what earns, and how each job goes. */
export function Overview() {
  const { api, go } = useAdmin();
  const { data, error, busy, reload } = useLoad(() => api.overview(), "overview");
  const stores = data && ([["Google Play", data.googlePlay], ["App Store", data.appStore], ["Microsoft Store", data.microsoftStore]] as const);

  return (
    <div className={s.stack}>
      <Head title="Overview" caption="Who plays, and how the jobs go." onRefresh={reload} />
      <Status busy={busy && !data} error={error} onRetry={reload} />
      {data && stores && (
        <>
          <Tiles
            tiles={[
              { label: "Accounts", value: f.number(data.accounts), note: `${f.number(data.newThisWeek)} new this week` },
              { label: "Played today", value: f.number(data.activeToday), note: `${f.number(data.activeThisWeek)} this week` },
              { label: "Jobs started today", value: f.number(data.jobsToday) },
              { label: "Ads watched today", value: f.number(data.adsToday) },
              { label: "Cash packs sold", value: f.number(data.packsThisMonth), note: "last 30 days, no test purchases" },
            ]}
          />

          <Section title="Stores" note="Whether the server can check purchases made in each.">
            <button className={s.buttonQuiet} onClick={() => go("/purchases")}>
              Purchases
            </button>
          </Section>
          <div className={s.cardFlush}>
            {stores.map(([name, on]) => (
              <div key={name} className={s.row}>
                <span className={s.rowMain}>
                  <span className={s.rowTitle}>{name}</span>
                </span>
                <span className={on ? s.badgeSuccess : s.badge}>{on ? "Key set" : "No key yet"}</span>
              </div>
            ))}
          </div>

          <Section title="Jobs" note="Started and got away with in the last 30 days. A low share means the job is hard, or broken." />
          <div className={s.cardFlush}>
            {data.jobs.map((job, i) => (
              <div key={job.scene} className={s.row}>
                <span className={s.rowMain}>
                  <span className={s.rowTitle}>
                    {i + 1}. {job.scene.replace(/([a-z])([A-Z])/g, "$1 $2")}
                  </span>
                  <span className={s.small}>
                    {f.number(job.started)} started · {f.number(job.passed)} got away
                  </span>
                </span>
                <span className={s.badge}>{job.started > 0 ? `${Math.round((100 * job.passed) / job.started)}%` : "—"}</span>
              </div>
            ))}
          </div>
        </>
      )}
    </div>
  );
}
