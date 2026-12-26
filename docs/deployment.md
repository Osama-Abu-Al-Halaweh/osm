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

## Deploy again

Render → Laqeetha → **Manual Deploy** → **Deploy latest commit**.
When the deployment is finished, `/health` shows the last commit of `main`. The old version answers until the new one is ready.

New migrations are applied when the new version starts. Before a deployment with a migration, download a backup of the
database from the MonsterASP.NET control panel.

## Go back to an older version

1. Render → Laqeetha → **Events** → choose an older deployment → **Rollback**.
2. Check the commit on `/health`.
3. Fix the problem in a new Pull Request, and deploy again.

- On the free plan Render keeps an old build for 7 days only. For an older version use **Manual Deploy** → **Deploy a specific commit**.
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
