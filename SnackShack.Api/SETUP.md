# Setting up the server (Android first)

Secrets and variables go in the repository on GitHub: Settings > Secrets and variables > Actions. Secrets have a tab of
their own, variables too.

## 1. The server, once

A Linux server with Docker (with the compose plugin), git and curl. The user the deploys sign in as must be able to run
`docker` and write to `/opt`.

```bash
sudo git clone https://github.com/Yehor-Organization/Snack-Shack-Robbery.git /opt/Snack-Shack-Robbery
sudo chown -R "$USER" /opt/Snack-Shack-Robbery
cd /opt/Snack-Shack-Robbery && git fetch     # must work without asking for a password
```

If the repository is private, `git fetch` needs a read-only deploy key or a saved token on the server.
AppSkeleton is cloned next to it by the first deploy.

Two addresses point at the server, and its reverse proxy (HTTPS) passes them on:

| Address | To |
|---|---|
| `api.<domain>` | `127.0.0.1:8094` |
| `admin.<domain>` | `127.0.0.1:8096` |

## 2. Needed

| Secret | What |
|---|---|
| `SERVER_HOST`, `SERVER_USER`, `SERVER_SSH_KEY` | The server's address, the user, and that user's private SSH key |
| `REPO_TOKEN` | A GitHub token that can read YehorSkudilov/AppSkeleton |
| `POSTGRES_PASSWORD` | `openssl rand -hex 24`. Don't change it later: the database keeps the first one |
| `JWT_SIGNING_KEY` | `openssl rand -base64 48`. Changing it signs everyone out |
| `SMTP_PASSWORD` | The mail account's password |

| Variable | What |
|---|---|
| `API_BASE_URL` | `https://api.<domain>` |
| `ADMIN_WEB_URL` | `https://admin.<domain>` |
| `ADMIN_BOOTSTRAP_EMAILS` | The email that becomes the first SuperAdmin |
| `SMTP_HOST`, `SMTP_USERNAME`, `SMTP_FROM_ADDRESS` | The mail account that sends the codes |
| `SMTP_PORT` | Only if it isn't 587 |
| `API_PORT`, `ADMIN_WEB_PORT` | Only if 8094 or 8096 is taken |

## 3. Can wait

| What for | Set |
|---|---|
| Publishing from the admin web | Secret `SERVER_GITHUB_TOKEN`: this repository, Actions read and write, Contents read |
| The website | Variables `WEB_SITE_URL` (`https://<domain>`) and `CONTACT_EMAIL` (shown on the support, privacy and account deletion pages); `WEB_PORT` only if 8098 is taken. Point the reverse proxy at that port, then run Publish with "Website" ticked |
| Store buttons on the website | Variables `PLAY_STORE_URL`, `APP_STORE_URL`, `MAC_STORE_URL`, `MS_STORE_URL`; without one it says "Coming soon" |
| Sign in with Google, in the game and the admin web | Variable `GOOGLE_WEB_CLIENT_ID`: a "Web application" OAuth client with `https://admin.<domain>` as JavaScript origin and `https://api.<domain>/api/auth/google/callback` as redirect URI |
| Sign in with Microsoft | Variable `MICROSOFT_SIGNIN_CLIENT_ID`: an Entra app for work and personal accounts. Redirect URIs: Web `https://api.<domain>/api/auth/microsoft/callback` with "ID tokens" ticked, and Single-page application `https://admin.<domain>/auth-callback.html` |
| Sign in with Apple | Variable `APPLE_SIGNIN_SERVICES_ID`: a Services ID with return URLs `https://api.<domain>/api/auth/apple/callback` and `https://admin.<domain>/` |
| Ads | Variable `ADMOB_ANDROID_APP_ID`; the ad unit goes in the admin web's Settings |
| Cash packs on Google Play | No new secret: `SERVICE_ACCOUNT_JSON` is used. Its account needs "View financial data" and "Manage orders and subscriptions" in Play Console |

In AdMob, the rewarded ad unit's server-side verification URL is `https://api.<domain>/api/ads/reward`.

The game shows no ads until both the variable and the ad unit are set. Before the first release with ads, tick "contains ads" and fill in the advertising ID and data safety forms in Play Console, and make a consent message in AdMob (Privacy & messaging) for players in Europe.

In Play Console, the cash packs are one-time products with the ids `cash_small`, `cash_medium`, `cash_large` and
`cash_huge`. Prices are set there. Then switch cash packs on in the admin web's Settings; until then the game shows no "Get cash" button.
Accounts under License testing in Play Console can buy without paying. The Windows game sells nothing yet.

Windows, iPhone and Mac need more; every name is in `.github/workflows/PublishApp.yml`.

## 4. First deploy

1. Run Publish with only "API" and "Admin web" ticked.
2. `https://api.<domain>/health` answers `{"status":"ok"}`.
3. On the admin web, Create account with the bootstrap email and enter the emailed code.
