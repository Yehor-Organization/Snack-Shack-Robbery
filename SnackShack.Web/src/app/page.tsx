import type { Metadata } from "next";
import { Art } from "@/components/Art";
import { DeviceDownload } from "@/components/DeviceDownload";
import { DownloadButton } from "@/components/DownloadButton";
import { MobileCta } from "@/components/MobileCta";
import { StoreButtons } from "@/kit";
import { jobCount, jobs } from "@/lib/jobs";
import { isOut, platforms, site } from "@/lib/site";
import styles from "./page.module.css";

export const metadata: Metadata = { alternates: { canonical: "/" } };

const steps = [
  { title: "Take it", text: "Find the snacks on your list and hide them in your pockets. Hiding loot takes a moment, so don't do it in front of anyone." },
  { title: "Stay unseen", text: "Crouch behind shelves, duck into hiding places and keep out of the cameras. Running is quick, but guards hear it." },
  { title: "Get out", text: "Every place has its own way out. Hop on the freight train, take the lifeguards' speedboat or borrow a police car." },
];

const tricks = [
  { art: "camera_body", title: "Switch off cameras", text: "Get close enough and that camera takes a little nap." },
  { art: "bag", title: "Blame a shopper", text: "Slip your loot onto somebody else and let them do the explaining." },
  { art: "guard", title: "Know your guards", text: "They patrol, they look, they listen." },
  { art: "backpack", title: "Bribe the staff", text: "Workers report what they see, unless you make it worth their while." },
];

const questions = [
  { q: "Can I play offline?", a: "Yes. Sign in once, and after that you can play without internet. Your progress is saved on your device and goes online the next time you're connected." },
  { q: "Do I need an account?", a: "Yes, with an email address and a password. It keeps your cash, jobs and clothes safe if you change or lose your device." },
  { q: "What is sugar?", a: "Your energy. Every job takes one lump, a clean getaway gives it back, and lost lumps return with time." },
  { q: "Do I have to pay for anything?", a: "No job needs real money. You earn cash by stealing and spend it on gear and clothes. Where the store sells them, there are optional packs of in-game cash." },
  { q: "What can I play it on?", a: "It's made for Android, iPhone and iPad, Mac and Windows. The download section shows which of them are out now." },
];

export default function Home() {
  return (
    <>
      <section className={styles.hero}>
        <div className={`container ${styles.heroInner}`}>
          <div className={styles.heroText}>
            <h1>
              Steal every <em>snack.</em>
            </h1>
            <p>
              Snack Shack Robbery is a first-person stealth game with very low stakes. Sneak past the guards, stuff your pockets and make a
              ridiculous getaway.
            </p>
            <div className={styles.actions}>
              <DownloadButton label={isOut ? "Get the game" : "See where it's coming"} />
              <a href="#jobs" className="btn btn-secondary">
                Look at the jobs
              </a>
            </div>
          </div>
          <div className={styles.scene}>
            <span className={styles.sun} aria-hidden="true" />
            <Art name="thief" alt="The thief: red beanie, dark glasses, black hoodie" className={styles.thief} eager />
            <Art name="burger" className={`${styles.loot} ${styles.lootA}`} eager />
            <Art name="golden_donut" className={`${styles.loot} ${styles.lootB}`} eager />
            <Art name="icecream" className={`${styles.loot} ${styles.lootC}`} eager />
            <Art name="popcorn" className={`${styles.loot} ${styles.lootD}`} eager />
          </div>
        </div>
      </section>

      <section id="jobs" className="section">
        <div className="container">
          <div className="section-head">
            <h2>{jobCount} jobs on the board</h2>
            <p>It starts with a pie on a farm. It ends on the moon.</p>
          </div>
          <ul className={styles.board}>
            {jobs.map((job) => (
              <li key={job.no} className={styles.note}>
                <span className={styles.pin} aria-hidden="true" />
                <div className={styles.noteTop}>
                  <span className="poster">{job.no}</span>
                  <span>${job.pay}</span>
                </div>
                <Art name={job.art} className={styles.noteArt} />
                <h3 className="poster">{job.title}</h3>
                <p className={styles.place}>{job.place}</p>
                <p>{job.text}</p>
              </li>
            ))}
          </ul>
          <p className={styles.more}>And {jobCount - jobs.length} more, in a zoo, a pirate ship, a haunted house, a volcano lair...</p>
        </div>
      </section>

      <section id="how" className="section">
        <div className="container">
          <div className="section-head">
            <h2>How to rob a snack shack</h2>
          </div>
          <ol className={styles.steps}>
            {steps.map((s) => (
              <li key={s.title}>
                <h3 className="poster">{s.title}</h3>
                <p>{s.text}</p>
              </li>
            ))}
          </ol>
          <div className={styles.tricks}>
            {tricks.map((t) => (
              <article key={t.title}>
                <Art name={t.art} />
                <div>
                  <h3>{t.title}</h3>
                  <p>{t.text}</p>
                </div>
              </article>
            ))}
          </div>
        </div>
      </section>

      <section className={`section ${styles.homeBand}`}>
        <div className={`container ${styles.home}`}>
          {/* eslint-disable-next-line @next/next/no-img-element */}
          <img src="/home.webp" width={1600} height={738} alt="The thief's apartment in the game, with the job board on the wall next to a yellow fridge" loading="lazy" />
          <div>
            <h2>Home sweet hideout</h2>
            <p>
              Between jobs you&apos;re in your apartment. Pick the next job off the board, raid the fridge and see your trophies pile up on the
              shelf.
            </p>
            <p>
              Spend your cash on soft socks that keep you quiet or a jammer for the cameras. Then dress up: some hats are for sale, but the
              king&apos;s crown and the police cap have to be stolen.
            </p>
          </div>
        </div>
      </section>

      <section id="faq" className="section">
        <div className="container">
          <div className="section-head">
            <h2>Questions</h2>
          </div>
          <div className={styles.faq}>
            {questions.map((f) => (
              <details key={f.q}>
                <summary>{f.q}</summary>
                <p>{f.a}</p>
              </details>
            ))}
          </div>
        </div>
      </section>

      <section id="download" className="section">
        <div className={`container ${styles.download}`}>
          <Art name="police_car" className={styles.car} />
          <h2>{isOut ? "Get the game" : "Coming soon"}</h2>
          <p>{isOut ? "One account keeps your loot safe on every device." : `${site.name} is on its way to these stores.`}</p>
          {isOut && <DeviceDownload />}
          <StoreButtons platforms={platforms} />
        </div>
      </section>
      {isOut && <MobileCta />}
    </>
  );
}
