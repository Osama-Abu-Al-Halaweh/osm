# Decision: Hosting for the demo

**Status:** Accepted on 2026-12-26 · **Tickets:** LAQ-30 (comparison), LAQ-74 (final decision)

## Final decision

| Part | Where | Plan |
|---|---|---|
| Web application (Docker image) | **Render**, region Frankfurt: https://laqeetha.onrender.com | Free |
| Database (SQL Server 2025) | **MonsterASP.NET**, EU (Germany) | Free |

How it is set up and used: [docs/deployment.md](../deployment.md).

### Why this is not the first recommendation

On 2026-12-20 we recommended Azure for Students, and we did not recommend Render. Three facts changed the decision:

1. **Azure for Students refused the account.** On 2026-12-26 the academic verification passed, but the last step answered
   "You're not eligible for an Azure free account".
2. **Render alone is not enough.** It has no SQL Server, and a SQL Server container needs at least 2 GB of memory. The free plan has 512 MB.
3. **MonsterASP.NET alone is not enough for us.** It can host the application and the database, but on the free plan HTTPS
   must be requested with a support ticket. Our login cookie is sent over HTTPS only, so we cannot depend on that.

Together they work: Render gives HTTPS and runs our Docker image, and MonsterASP.NET gives a real SQL Server.
The approved database engine did not change.

### What we accept

- The first request after 15 quiet minutes takes about one minute.
- The application and the database are at two companies, so every query goes over the internet (encrypted).
- There are no automatic backups and no availability guarantee. This is acceptable for a course demo, not for real use.

### Limits checked on 2026-12-26 (official pages)

| Limit | Source |
|---|---|
| Render free: 512 MB memory, 0.1 CPU, 750 hours per month, sleeps after 15 minutes without traffic, about one minute to wake up, local files are lost on every restart | https://render.com/docs/free |
| MonsterASP.NET free: 1 database of 1 GB, SQL Server 2025, HTTPS on the free address only after a support ticket | https://www.monsterasp.net/ASP.NET-Freehosting/ |
| MonsterASP.NET free: no daily backups | https://www.monsterasp.net/Pricing/ |
| MonsterASP.NET databases: remote access is turned on in the control panel, a `.bak` backup can be downloaded by hand | https://www.monsterasp.net/MSSQL-Hosting/ |

The MonsterASP.NET pages do not say what happens to a free account that is not used for a long time.

---

# History: the original comparison (feasibility spike)

**Status at that time:** Proposed · **Ticket:** LAQ-30 (TT-14) · **All prices and limits checked on 2026-12-20**

Everything below is kept as it was written on 2026-12-20. The final decision above replaces its recommendation.

## Question

Where can we host the ASP.NET Core (.NET 10) application **and** a SQL Server database for a short course demo,
for free or with student benefits?

## What we need

- Runs ASP.NET Core on .NET 10.
- A real SQL Server database (the approved engine; EF Core migrations must apply).
- HTTPS (the app uses cookie authentication and HTTPS redirection).
- Enough to survive a demo of a few days with a handful of users. No production traffic.

## Options compared

| Option | SQL Server support | Free limits (checked on 2026-12-20) | HTTPS | Sleeps? | Setup effort |
|---|---|---|---|---|---|
| **Azure for Students** + **Azure App Service (F1 Free)** + **Azure SQL Database free offer** | Yes: Azure SQL Database (managed SQL Server engine) | Azure for Students: $100 credit, no credit card, for full-time university students, 12 months (renewable while still a student). App Service F1: 60 CPU minutes/day, 1 GB RAM, 1 GB storage, no SLA. Azure SQL free offer: per database 100,000 vCore seconds/month, 32 GB data, 32 GB backup; up to 10 free databases per subscription; with "auto-pause" the database stops until next month when the allowance is used | Yes, on the free `*.azurewebsites.net` address. Custom-domain TLS needs Basic (B1) or higher | F1: yes, the app unloads after about 20 idle minutes (no Always On); first request is a cold start. Free SQL DB can auto-pause | Medium: create resources in the portal, set the connection string as an App Service setting, deploy with `dotnet publish` or GitHub Actions |
| **MonsterASP.NET Free** | Yes: MSSQL database included | 1 website, 5 GB storage, 256 MB dedicated RAM, 1 database of 1 GB (MSSQL, MySQL or PostgreSQL), EU datacenter, no automatic backups (manual `.bak` download), no custom domains (`*.runasp.net` subdomain). Supports ASP.NET Core on .NET 8–11 | Not confirmed on the pages we read for the free subdomain; check before relying on it | Not stated on the pages we read | Low: Windows/IIS host, publish with Web Deploy or FTP, create the database in their panel |
| **Render (Free web service)** + SQL Server container | No managed SQL Server. A SQL Server container needs at least 2 GB RAM, the free instance has 512 MB | 512 MB RAM, 0.1 CPU, 750 instance hours/month per workspace, no persistent disk on free web services | Yes (`*.onrender.com`) | Yes, after 15 minutes without traffic; waking takes up to about a minute | Medium for the app (Docker image). **Not possible** for SQL Server on the free tier |
| **Railway** (trial / Free / Hobby) + SQL Server container | No managed SQL Server; would run the `mssql/server` image as a service (needs at least 2 GB RAM) | Trial: one-time $5, 30 days, 1 GB RAM per service. Free plan after the trial: 0.5 GB RAM per service (sources disagree on the monthly credit: $5 vs $1). Hobby: $5/month including $5 usage, then $10 per GB RAM/month | Yes (`*.up.railway.app`) | Free-plan services sleep when idle | Medium. SQL Server does **not fit** the free or trial RAM limit; on Hobby, 2 GB RAM alone costs about $20/month |

## Findings

1. **SQL Server can be hosted for free**, so the approved database engine does not need to change.
   Two options include it: the Azure SQL Database free offer and the MonsterASP.NET free database.
2. Container platforms with generous free tiers (Render, Railway) do not offer SQL Server, and a self-hosted SQL Server
   container needs at least 2 GB RAM. That is more than their free limits, so they only work for the app, not the database.
3. Free app tiers sleep when idle (Azure F1, Render). For a demo this only means a slow first request;
   we open the site a few minutes before the presentation.
4. Azure F1 has a 60 CPU-minutes/day quota. A short demo stays far below it, but load testing on F1 would hit the limit.

## Recommendation

**Use Azure for Students: Azure App Service + Azure SQL Database (free offer).**

- It is real SQL Server with EF Core migrations, managed backups and HTTPS on `*.azurewebsites.net`.
- No credit card is needed with Azure for Students.
- Start on App Service **F1 (Free)**. If the cold start or CPU quota is a problem during the demo week,
  switch the plan to **B1** for those days and pay from the $100 student credit (B1 Linux is listed at about $13/month).
- The connection string is stored as an App Service setting / connection string (never in the repository),
  matching how the app already reads `ConnectionStrings:DefaultConnection`.

**Fallback:** MonsterASP.NET Free (one site + one 1 GB MSSQL database) if a team member cannot activate Azure for Students.
Check that HTTPS works on the free subdomain before choosing it.

**Not recommended:** Render or Railway for this project, because SQL Server does not fit their free tiers.

## Risks / open points

- Azure for Students requires each account to be verified as a full-time university student.
- The Azure SQL free offer gives no SLA, and with auto-pause the database stops for the rest of the month if the
  allowance is used. Keep the "auto-pause" option on so it never costs money.
- Some limits above come from third-party pages where the official page was not available to us; they are marked in the
  sources list. Check them again before the deployment sprint.

## Sources (all checked on 2026-12-20)

Official:
- Azure for Students: https://azure.microsoft.com/en-us/free/students
- About the Azure for Students program: https://learn.microsoft.com/en-us/azure/education-hub/azure-dev-tools-teaching/azure-students-program
- Azure SQL Database free offer: https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer?view=azuresql
- Azure SQL Database free offer FAQ: https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer-faq?view=azuresql
- Azure App Service pricing (Linux): https://azure.microsoft.com/en-us/pricing/details/app-service/linux/
- MonsterASP.NET free hosting: https://www.monsterasp.net/ASP.NET-Freehosting/
- MonsterASP.NET pricing: https://www.monsterasp.net/Pricing/
- Render free instances: https://render.com/docs/free
- Railway free plan: https://docs.railway.com/pricing/free-plan
- SQL Server on Linux requirements (2 GB minimum memory): https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-setup

Third-party (used where the official page did not show the detail):
- App Service F1 limits (CPU minutes, idle unload): https://kloudvin.com/article/azure-app-service-plans-tiers-explained-free-to-isolated/
- Free tiers side by side: https://flaviocopes.com/hosting-free-tiers/
- Render free tier details (wake time, instance hours): https://justinmckelvey.com/blog/is-render-free
- Railway pricing details (Hobby usage rates): https://devshot.co/blog/railway-pricing
