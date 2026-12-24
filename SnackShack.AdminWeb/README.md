# Snack Shack Robbery admin (web)

The game's back office in the browser: players and their games (give cash, sugar or things to wear, start over), cash packs
bought in the stores, sugar, prices and ads (Settings), and the shared screens every app's admin has: Deployments, Bugs,
Mail, Finances, Logs, Stats, Access and Account. Bugs lists every crash and error from the game, the server and this site,
one report per distinct error, to mark in progress, done or ignored.

Accounts are made here (**Create account**: email and password) and signed in the same way (the kit's
`identityAuth`). An account gets in once it has a role and its email is verified with an emailed code: the first
SuperAdmins are the API's `Admin__BootstrapEmails`, and a SuperAdmin gives others roles in the **Access** tab. Each tab
shows only to roles allowed it. Sessions refresh on their own (30 days).

A static Next.js export (one page; screens are picked by the part after `#`), served by nginx in Docker. The shell,
sign-in and shared screens are AppSkeleton's admin kit (`AppSkeleton/Web/admin`), copied into `src/kit` by
`scripts/kit.mjs` on install, dev and build, so AppSkeleton must be cloned next to this repository.

```bash
npm install
NEXT_PUBLIC_API_URL=http://localhost:5180 npm run dev
```

Deployed by the **Publish Admin Web** workflow. The API only answers browsers on the addresses in
`Cors__AllowedOrigins`, which it takes from the `ADMIN_WEB_URL` variable.
