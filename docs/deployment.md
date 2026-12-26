# Deployment

The live application: **https://laqeetha.onrender.com**
(after 15 minutes without visitors, the first page takes about one minute).

Why these two hosts: [decisions/hosting.md](decisions/hosting.md).

## Architecture

```mermaid
flowchart LR
    B[Browser] -- HTTPS --> P[Render proxy<br/>ends HTTPS]
    P -- HTTP + X-Forwarded-Proto --> A[Laqeetha container<br/>ASP.NET Core, port 8080]
    A -- encrypted SQL connection --> D[(SQL Server 2025<br/>MonsterASP.NET)]
```

- Render builds the image from `src/Laqeetha.Web/Dockerfile` and runs one container.
- The container stores nothing. All data, and the keys that protect the login cookies, are in the database.

## Settings on Render

| Setting | Value |
|---|---|
| Service type and plan | Web Service, Docker, Free |
| Region | Frankfurt |
| Repository and branch | this repository, `main` |
| Root Directory | `src/Laqeetha.Web` |
| Auto-Deploy | Off |
| Health Check Path | empty (see "Known limits") |

Environment variables:

| Name | Value | Why |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | No sample data and no detailed error pages |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` | Render ends HTTPS. The application must trust the header `X-Forwarded-Proto` to know that the visitor used HTTPS |
| `Database__MigrateOnStartup` | `true` | Applies the missing EF Core migrations when the application starts |
| `PORT` | `8080` | The port of the container |
| `ConnectionStrings__DefaultConnection` | **secret**, only on Render | The database |

Render sets `RENDER_GIT_COMMIT` itself. The application shows it on `/health`.

**Secrets** are entered on Render by the repository owner. They are never written in the repository, Jira, a chat or a screenshot.

## Check the application: /health

Open https://laqeetha.onrender.com/health. No login is needed.

| Answer | Meaning |
|---|---|
| 200 `{"status":"Healthy","commit":"..."}` | The application runs and the database answers. `commit` is the deployed commit |
| 503 `{"status":"Unhealthy","commit":"..."}` | The application runs, but the database does not answer (this answer can take about 20 seconds) |
| No answer for about a minute, then 200 | The service was asleep |

The answer never contains error texts, server names or connection data.

## The pipeline: from a Pull Request to the live site

The workflow is `.github/workflows/ci.yml`.

```mermaid
flowchart LR
    PR[Pull Request] --> CI1[build-and-test]
    CI1 -- green + review --> M[Merge to main]
    M --> CI2[build-and-test]
    CI2 -- green --> D[deploy]
    D --> H[/health shows the new commit]
```

| Event | What runs |
|---|---|
| Push to a branch, or a Pull Request | `build-and-test` only: code format, build and all tests |
| Merge to `main` | `build-and-test`, then `deploy` |

The job `deploy`:

1. calls the **deploy hook** of Render for exactly this commit (`ref=<commit>`). The hook is a secret URL, saved in
   GitHub as `RENDER_DEPLOY_HOOK_URL`. The log shows only the HTTP status code;
2. asks `/health` every 15 seconds until it answers 200 with this commit. After 20 minutes it fails.

If the tests fail, nothing is deployed. If the new version does not start, Render keeps the old one, and the job turns red.

Only one deployment runs at a time, and a running one is never cancelled. If two more merges arrive while it runs, GitHub
keeps only the newest one waiting. The older one shows "cancelled", and its change is part of the newer commit.

| Message in the job | What to do |
|---|---|
| `The secret RENDER_DEPLOY_HOOK_URL is missing` | The repository owner adds the secret (Settings → Secrets and variables → Actions), then **Re-run failed jobs** |
| `Render did not accept the deployment (HTTP ...)` | 401 or 404: the hook was changed on Render, or the commit is not on GitHub. Update the secret |
| `The live site does not run ... after 1200 seconds` | Open the deployment log on Render. Also check that `/health` answers 200 |

If the hook URL is ever shown to someone, create a new one on the same page (Render → Laqeetha → Settings → Deploy Hook), then update the secret.

Auto-Deploy stays **Off** on Render. Otherwise Render would deploy without waiting for the tests.

## Deploy by hand

Normally the pipeline does this. By hand: Render → Laqeetha → **Manual Deploy** → **Deploy latest commit**.
When the deployment is finished, `/health` shows the last commit of `main`. The old version answers until the new one is ready.

New migrations are applied when the new version starts. Before a deployment with a migration, download a backup of the
database from the MonsterASP.NET control panel.

## Go back to an older version

1. Render → Laqeetha → **Events** → choose an older deployment → **Rollback**.
2. Check the commit on `/health`.
3. Fix the problem in a new Pull Request, and deploy again.

- On the free plan Render keeps an old build for 7 days only. For an older version use **Manual Deploy** → **Deploy a specific commit**.
- Another way: GitHub → **Actions** → the run of an older merge → re-run the job `deploy`. It deploys the commit of that run.
- The next merge to `main` deploys the newest code again, so fix the problem before the next merge.
- A rollback changes the application, **not the database**. Migrations stay applied. The version before the table
  `DataProtectionKeys` also works with it, because it ignores the extra table.
- Versions before LAQ-74 have no `/health`: it answers 404.

## When the service sleeps

- The free service stops after 15 minutes without traffic. The next visitor waits about one minute.
- Users stay logged in after a restart, because the keys of the login cookies are in the database. The 30-minute inactivity limit still applies.
- Before a presentation, open the site a few minutes earlier.

## Known limits

- Free plan: 512 MB memory, 0.1 CPU and 750 hours per month (checked on 2026-12-26).
- One database of 1 GB, with no automatic backups.
- **Do not enter `/health` as the Health Check Path on Render.** Render restarts a service after 60 seconds of failed
  checks. A short database problem would then restart the application again and again.
- If the database does not answer while the application starts, the application stops, because it cannot apply the migrations.
  The reason is in the log on Render.
- The keys of the login cookies are stored without extra encryption. Whoever can read the database could create a login
  cookie, so the database password must stay secret.
- The log line `Failed to determine the https port for redirect` is harmless. It appears for internal requests of Render,
  which come without the header `X-Forwarded-Proto`. Visitors always use HTTPS. Do not add an HTTPS port setting: these
  internal requests would then be redirected instead of answered.
