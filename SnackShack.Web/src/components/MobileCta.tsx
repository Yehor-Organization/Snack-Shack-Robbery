"use client";

import { useEffect, useState } from "react";
import { DownloadButton } from "./DownloadButton";
import styles from "./MobileCta.module.css";

// A download bar along the bottom on phones, once the hero's own button has scrolled away. Hidden over the download
// section itself, where the store buttons are. While it shows, the header's Get the app steps aside (html
// data-mobile-cta, see Header.module.css), so there's one button to get the app, not two.
export function MobileCta() {
  const [show, setShow] = useState(false);

  useEffect(() => {
    const download = document.getElementById("download");
    const update = () => {
      const r = download?.getBoundingClientRect();
      const overDownload = r ? r.top < window.innerHeight && r.bottom > 0 : false;
      const showing = window.scrollY > 520 && !overDownload;
      setShow(showing);
      document.documentElement.dataset.mobileCta = showing ? "1" : "0";
    };
    update();
    window.addEventListener("scroll", update, { passive: true });
    return () => {
      window.removeEventListener("scroll", update);
      delete document.documentElement.dataset.mobileCta;
    };
  }, []);

  return (
    <div className={`${styles.bar} ${show ? styles.show : ""}`} aria-hidden={!show}>
      {/* eslint-disable-next-line @next/next/no-img-element */}
      <img src="/logo.png" alt="" width={36} height={36} />
      <div className={styles.text}>
        <b>Snack Shack Robbery</b>
        <span>Steal every snack</span>
      </div>
      <DownloadButton label="Get it" className={`btn btn-primary ${styles.btn}`} />
    </div>
  );
}
