# Laqeetha — rules for Claude Code

## Project
Campus Lost & Found web app for Palestine Polytechnic University (course: Software Engineering Laboratory).
Simplified lab prototype. Actors: Student and SecurityOfficer only. No Admin role.
Team: Osama Abu Al-Halaweh (leader), Mostafa Al-Natsheh, Omar Ahmad Khamaiseh.

## How this repository is used (read carefully)
- This repository (`osm`, https://github.com/Osama-Abu-Al-Halaweh/osm) is the team's PREPARATION repository. All code is written here.
- The official repository is `Laqeetha` (https://github.com/Osama-Abu-Al-Halaweh/Laqeetha). You never push to it.
  After each sprint, every ticket owner copies their ticket's files from this repository into `Laqeetha`
  and commits them from their own GitHub account, following a PDF guide that you generate (see "Sprint handoff").
- `_team/` and `CLAUDE.md` exist ONLY here. They are never copied to `Laqeetha`, so:
  - nothing outside `_team/` may mention `osm`, `_team`, Claude, AI or this workflow (code, comments, README, docs);
  - ticket commits must not touch `_team/` or `CLAUDE.md`.
- Sprint plans (ticket specs, owners, order) are in `_team/sprints/sprint-<N>.md` (sprints 1–7).
  API rules: `_team/sprints/sprint-2.md` and `sprint-3.md`. Routes, response shapes and pages: `_team/sprints/api-contract.md`.

## Keep the existing structure
- The folder structure already in `src/Laqeetha.Web` and `tests/` is fixed. Put new files in the matching existing folder.
- Do not create new top-level folders except the ones a ticket names (e.g. `docs/decisions/`, `.github/workflows/`).
- Remove a folder's `.gitkeep` only in the commit that adds the first real file to that folder.

## How to implement a sprint
0. Start check (sprint 2 and later): clone the official repository READ-ONLY to a temporary folder outside this repository.
   Every ticket of the previous sprint must be merged into its `main`, and its files must equal this repository's files
   (ignore `_team/`, `CLAUDE.md`, `bin/`, `obj/`). If not, STOP and list the differences: the team must finish the previous
   handoff first. Never start a sprint on top of an unfinished handoff.
1. Work on `main` of this repository. Pull first.
2. Implement the sprint's tickets in the order given in its plan, ONE COMMIT PER TICKET.
   - The commit contains only that ticket's changes.
   - Commit message: `LAQ-<n>: short description` (English, no owner name, no mention of AI).
3. For every ticket: run `dotnet build` and `dotnet test` (integration tests need SQL Server: `docker compose up -d db` once it exists, or LocalDB). Fix failures before committing.
4. After the last ticket: push `main`, then do the Sprint handoff below and push again.
5. Never rewrite pushed history (no force push, no amend of pushed commits).

## Sprint handoff (after every sprint)
First check the official repository READ-ONLY (clone it to a temporary folder OUTSIDE this repository, never push):
which tickets are already merged into its `main` (commit messages `LAQ-<n>:`), and whether its files match this repository's
state just before the sprint's first ticket that is not merged yet. Mark merged tickets "already done — skip" in the PDFs.
If the official repository differs in an unexpected way, stop and tell me before generating anything.

Create `_team/handoff/sprint-<N>/` with:

A. One folder per ticket commit of the sprint (find each by its `LAQ-<n>:` message; ignore merge commits):
   - `LAQ-<n>/files/` : the FULL content of every file added or modified by that commit, as it was AT THAT COMMIT
     (`git show <commit>:<path>`), at the same relative path as in the repository.
   - `LAQ-<n>/deleted.txt` : paths deleted by that commit (empty file if none).
   Use `git diff --name-status <commit>^ <commit>`.

B. One PDF per team member: `Sprint <N> - Osama.pdf`, `Sprint <N> - Mostafa.pdf`, `Sprint <N> - Omar.pdf`.
   Write each as an HTML file first, then convert with Edge headless (fallback: Chrome):
   `msedge --headless --disable-gpu --no-pdf-header-footer --print-to-pdf="<out>.pdf" "<in>.html"`
   Language: Palestinian-friendly simple Arabic (dir="rtl"), with every command, path, file name and code in
   left-to-right code blocks. Clean, printable layout. Each PDF contains:
   1. The sprint order table for ALL tickets (order, ticket, owner, depends on), with this member's rows highlighted,
      and the rule: "do your ticket only after the previous ticket in the table is merged into Laqeetha main".
   2. One-time setup (PowerShell, one command per line, never `&&`):
      `$OSM = "$HOME\Desktop\osm"` and `$LAQ = "$HOME\Desktop\Laqeetha"` (tell them to change the paths if different),
      and `cd $OSM; git pull` to get the handoff folders.
   3. For each of this member's tickets, numbered steps in PowerShell:
      - Jira: move the ticket to In Progress.
      - `cd $LAQ`, `git checkout main`, `git pull`, `git checkout -b feature/LAQ-<n>-<short-name>` (branch name from the plan).
      - Copy: `robocopy "$OSM\_team\handoff\sprint-<N>\LAQ-<n>\files" "$LAQ" /E` (explain that robocopy exit codes 0–7 mean success;
        also give the File Explorer alternative: copy the contents of the `files` folder into the Laqeetha folder and choose Replace).
      - Deletions: the exact `git rm -r --ignore-unmatch <path>` commands (group by folder when a whole folder is deleted),
        or "nothing to delete".
      - `dotnet build`, `dotnet test` (when tests exist), and what success looks like.
      - `git status`: the exact list of files they should see changed, and that no `bin/` or `obj/` file may appear.
      - `git add -A`, `git commit -m "<exact message>"`, `git push -u origin <branch>`.
      - Open a Pull Request on Laqeetha: exact title, and a ready-to-paste English description (files table + what each file does).
      - Ask a teammate to review and approve, merge, move the Jira ticket to In Review when the PR opens and to Done after merge,
        then tell the next person in the table.
      - "If something goes wrong": what to send to the team (the command output) instead of improvising.
   4. Defense preparation for this member's tickets: every file in 1–2 simple sentences, and the 2–3 questions the instructor
      is most likely to ask with short answers.
   A member with no tickets in the sprint still gets a short PDF with the order table and "review duties".

C. `OWNERS.md`: a table of every file added, changed or deleted in the sprint → ticket(s) → owner(s), in ticket order.
   A file changed by several tickets lists all of them in order (each owner copies it only in their own ticket's step).
   The same table, filtered to the member, appears in each PDF.

D. Commit everything in `_team/handoff/sprint-<N>/` as `Add sprint <N> handoff` and push.
   Then give me a final report: each ticket, its commit, build/test results, the choices you made on your own, and the PDF paths.

## Stack (fixed, do not change)
- C# / ASP.NET Core MVC on .NET 10, one web project: src/Laqeetha.Web (solution file: Laqeetha.slnx)
- SQL Server + Entity Framework Core (code-first, migrations)
- ASP.NET Core Identity with an INT-keyed extended user; COOKIE authentication. No JWT.
- Razor Views are page shells; data goes through /api/... with the JavaScript Fetch API.
- Patterns: Repository (DataAccess) and Factory (NotificationFactory). No other patterns.
- Tests: xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing.

## Layers (dependency direction: Presentation -> Business -> DataAccess -> DB)
- Controllers/ (MVC) and Controllers/Api/ : no business rules
- Business/Services (+ Interfaces), Business/Factories, Business/DTOs : all business rules
- Domain/Entities : the 7 entities (User, AuthorizedOfficer, LostReport, FoundItem, Claim, Handover, Notification)
- DataAccess/Context, Configurations, Repositories (+ Interfaces), Seed
- tests/ : unit (mocked repositories) and integration tests
- Namespaces match folders (Laqeetha.Web.Business.Services, ...).

## Status values (exact strings)
- LostReport: Open, Resolved
- FoundItem: Available, Reserved, Returned
- Claim: Pending, Approved, Rejected, Closed
- Notification.Type: ClaimApproved, ClaimRejected, ClaimClosed

## Rules
- Implement only the tickets of the current sprint plan. Do not add features, entities, columns, packages or patterns not listed.
- Parameterized queries only (EF Core / LINQ). Never build SQL from strings.
- No cascade deletes anywhere.
- Never commit secrets; connection strings come from user-secrets or environment variables.
- Never commit build output (bin/, obj/).
- Keep code simple and readable: three students must be able to explain every line.
- If the plan is unclear, choose the option that best matches the plan's rules and write your choice in the commit message body.
