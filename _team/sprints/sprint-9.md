# Sprint 9 — Hosting, automated deployment, NFR verification and README

The last code sprint. LAQ-77 (final report) and LAQ-78 (defense preparation) are NOT part of it.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-74 | Provision cloud hosting and deploy application and database | Osama | LAQ-30, LAQ-72 | `feature/LAQ-74-cloud-hosting` |
| 2 | LAQ-73 | CD pipeline: automated deployment on merge to main | Omar | LAQ-74, and the secret `RENDER_DEPLOY_HOOK_URL` | `feature/LAQ-73-cd-pipeline` |
| 3 | LAQ-76 | Non-functional verification pass | Mostafa | LAQ-73 | `feature/LAQ-76-nfr-verification` |
| 4 | LAQ-83 | Update README to the current project status | Mostafa | LAQ-76 | `feature/LAQ-83-readme` |

Rules for every ticket: `dotnet build` with 0 warnings and 0 errors; the format check passes; all tests pass.
Only one new package is allowed: `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore` (LAQ-74), same version as the other EF Core packages.
No `EnableRetryOnFailure`. The cookie, the anti-forgery check and HTTPS stay as strict as they are.
Test baseline before this sprint: 532 passed, 0 failed.

## State before the sprint
- Laqeetha `main` is `8e382b3` and equals `bcb214f` of this repository.
- The application is live at https://laqeetha.onrender.com (Render free plan, Docker, Frankfurt, Auto-Deploy Off).
- The database is SQL Server 2025 on the MonsterASP.NET free plan (EU).
- The connection string, the deploy hook and the passwords are never written here: this repository is public.

## LAQ-74 · Cloud hosting — Osama
1. Data protection keys in the database, with a fixed application name, so users stay logged in after a restart. One migration that creates the keys table only.
2. `GET /health`, anonymous, not under /api: status and deployed commit (`RENDER_GIT_COMMIT`, "unknown" when missing). 200 when the database answers, 503 when it does not. No details in the answer.
3. Check that `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` is enough behind Render. Code only if it is not.
4. `.env.example`: the missing production variables.
5. `docs/decisions/hosting.md`: the final decision (Accepted), with the original comparison as history.
6. `docs/deployment.md`: architecture, settings, redeploy, rollback, sleep, /health, known limits.

Done when: a login survives a restart, both /health cases are tested, and the migration changes no existing table.
After the merge: Osama presses Manual Deploy on Render and checks that /health shows the merged commit.

## LAQ-73 · CD pipeline — Omar
1. A `deploy` job in `ci.yml`: after build-and-test, only on a push to main of the Laqeetha repository, one at a time.
2. It calls the Render deploy hook for the exact commit, never prints the URL, then waits until /health answers 200 with this commit. Clear messages for a missing secret, a refused hook and the time limit.
3. `docs/deployment.md`: the pipeline part.

Done when: the shell part passes against a fake server and actionlint is clean.
Before the merge: Osama confirms that the secret `RENDER_DEPLOY_HOOK_URL` exists.

## LAQ-76 · Non-functional verification — Mostafa
1. `docs/verification/tt-20-results.md`: NFR-05 (measured locally with 1,000 items), NFR-10 (every Business Rule with its tests), and empty result tables for the manual checks NFR-07 and NFR-09.
2. One new test for the second half of BR-02 (the role cannot be chosen or changed).

Mostafa does the manual checks on the live site and fills in the results before his commit.
His final `tt-20-results.md` is the ONE allowed difference between Laqeetha and this repository.

## LAQ-83 · README — Mostafa
README.md shows the real state: live URL, what is implemented, stack, roadmap, local run, tests, CI and CD, links that exist.
Phase 4 stays "In progress" until the defense.
