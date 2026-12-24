# Snack Shack Robbery website

The game's marketing site: the jobs, how it plays, store links, support, privacy policy, terms and account deletion. Built
like the admin web: a static Next.js export (`out/`) served by nginx in Docker. The header, footer, store buttons and text
pages are AppSkeleton's site kit (`AppSkeleton/Web/site`), copied into `src/kit` by `scripts/kit.mjs` on install, dev and
build, so AppSkeleton must be cloned next to this repository.

```bash
npm install
npm run dev        # http://localhost:3000
```

`npm run build` needs `NEXT_PUBLIC_SITE_URL` and `NEXT_PUBLIC_CONTACT_EMAIL` (see `.env.example`). A platform without a store
link shows "Coming soon". The pictures in `public/art` are the game's models, made by `scripts/art.py`.

The privacy policy says what the game and its server really do. When that changes, change the page and its date
(`src/lib/site.ts`) too.

Deployed by the **Publish Website** workflow.
