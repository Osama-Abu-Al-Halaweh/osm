# Sprint 1 — Foundation

Goal: the skeleton builds, the schema is created by migration with seed data, repositories exist,
`docker compose up` and the tests run, and the hosting answer is known.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-12 | TT-01 MVC skeleton, DI, EF Core packages | Osama | – | `feature/LAQ-12-mvc-skeleton` |
| 2 | LAQ-13 | TT-02 Domain entities + extended Identity user | Osama | LAQ-12 | `feature/LAQ-13-domain-entities` |
| 3 | LAQ-14 | TT-03 DbContext + EF Core configurations | Mostafa | LAQ-13 | `feature/LAQ-14-dbcontext` |
| 4 | LAQ-15 | TT-04 Initial migration + seed data | Mostafa | LAQ-14 | `feature/LAQ-15-migration-seed` |
| 5 | LAQ-16 | TT-05 Repository layer + transaction boundary | Omar | LAQ-13, LAQ-14 | `feature/LAQ-16-repositories` |
| 6 | LAQ-17 | TT-11 Docker Compose local stack | Osama | LAQ-12 | `feature/LAQ-17-docker-compose` |
| 7 | LAQ-18 | TT-12 Test infrastructure | Omar | LAQ-12, LAQ-15 | `feature/LAQ-18-test-infra` |
| 8 | LAQ-30 | TT-14 Hosting feasibility spike (research, no code) | Omar | – | `feature/LAQ-30-hosting-spike` |

**Starting point (checked 2026-12-20):** this repository and Laqeetha both start at commit `a663b8a` (structure only, nothing implemented).
That commit wrongly tracks build output (`src/Laqeetha.Web/bin/`, `src/Laqeetha.Web/obj/`) and has no `.gitignore`.
Start from LAQ-12.

---

## LAQ-12 · TT-01 MVC skeleton (Osama)
1. Add the standard .NET `.gitignore` at the repository root (`dotnet new gitignore`) and remove the tracked build output:
   `git rm -r --cached src/Laqeetha.Web/bin src/Laqeetha.Web/obj` (and delete the folders). In the PDF, give Osama
   `git rm -r --cached --ignore-unmatch src/Laqeetha.Web/bin src/Laqeetha.Web/obj` for this step.
2. Keep the existing solution `Laqeetha.slnx` and project `src/Laqeetha.Web` (.NET 10). Turn the empty web project into MVC by hand
   (no `dotnet new mvc` sample code): `AddControllersWithViews`, exception handler + HSTS outside Development, HTTPS redirection,
   static files, routing, `UseAuthorization` (leave `UseAuthentication` as a commented placeholder until Identity), `MapControllers`
   for API controllers, default route `{controller=Home}/{action=Index}/{id?}`.
3. Add packages: Microsoft.EntityFrameworkCore.SqlServer, Microsoft.EntityFrameworkCore.Design, Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.x).
4. `Controllers/HomeController` with `Index` and `Error`; `Views/_ViewImports.cshtml`, `Views/_ViewStart.cshtml`, `Views/Shared/_Layout.cshtml`
   (header with the Laqeetha name, `RenderBody`, footer, optional `Scripts` section), `Views/Shared/Error.cshtml`, `Views/Home/Index.cshtml`
   placeholder page, `wwwroot/css/site.css` with simple base styles.
5. `appsettings.Development.json`: add `ConnectionStrings:DefaultConnection` for a local SQL Server with no password
   (e.g. `Server=localhost;Database=LaqeethaDb;Trusted_Connection=True;TrustServerCertificate=True`). No secrets.
6. Remove the `.gitkeep` of `Views/Shared` and `wwwroot/css` (they now hold real files).

Done when: `dotnet build` succeeds and `dotnet run` shows the placeholder page with the layout and CSS. No entities, DbContext, Identity or authentication yet.

---

## LAQ-13 · TT-02 Domain entities (Osama)
Create the seven entity classes in Domain/Entities exactly as below. Plain classes with navigation properties; no EF configuration attributes (configuration comes in TT-03). Use string properties for statuses with constants for the allowed values (e.g. a static class FoundItemStatus { public const string Available = "Available"; ... }).

```
User : IdentityUser<int>
  FirstName (string, max 50, required), LastName (string, max 50, required),
  StudentId (string?, max 20), EmployeeNumber (string?, max 20)
  Exactly one of StudentId / EmployeeNumber is set (enforced in TT-03 by a CHECK).
  Also add a role class : IdentityRole<int> (class name AppRole) for the int-keyed Identity.
AuthorizedOfficer
  AuthorizedOfficerId (int PK), EmployeeNumber (string, max 20, unique), IsRegistered (bool, default false)
LostReport
  LostReportId, OwnerId (FK User), ItemName (100), Description (1000), Location (100),
  DateLost (DateOnly or DateTime date), Status ("Open" default; Open/Resolved), CreatedAt (UTC)
FoundItem
  FoundItemId, ItemName (100), Description (1000), Location (100), DateFound (date),
  Status ("Available" default; Available/Reserved/Returned), CreatedAt (UTC)
Claim
  ClaimId, FoundItemId (FK FoundItem), ClaimantId (FK User), ProofDetails (2000),
  Status ("Pending" default; Pending/Approved/Rejected/Closed), CreatedAt (UTC),
  ReviewedById (int?, FK User), ReviewedAt (DateTime?)
Handover
  HandoverId, ClaimId (FK Claim, unique), OfficerId (FK User), HandoverAt (UTC)
Notification
  NotificationId, RecipientId (FK User), ClaimId (FK Claim, unique),
  Type (ClaimApproved/ClaimRejected/ClaimClosed), IsRead (bool, default false), CreatedAt (UTC)
```
There is no FoundItemId on Handover and no message column on Notification.
Done when: the project builds and the classes match this list.

## LAQ-14 · TT-03 DbContext + configurations (Mostafa)
1. Create DataAccess/Context/LaqeethaDbContext : IdentityDbContext<User, AppRole, int>, with DbSets for the six non-Identity entities. Register it in Program.cs with UseSqlServer("DefaultConnection") and AddIdentity/AddIdentityCore with roles, using RequireUniqueEmail = true. Do NOT configure cookies or password rules (TT-07 / TT-08).
2. One IEntityTypeConfiguration<T> per entity in DataAccess/Configurations, applied with ApplyConfigurationsFromAssembly. Implement exactly:
   - Lengths and required fields from TT-02.
   - Defaults: statuses (Open / Available / Pending), IsRegistered = 0, IsRead = 0, CreatedAt/HandoverAt = SYSUTCDATETIME().
   - CHECK constraints:
     - CK_User_StudentOrOfficer: exactly one of StudentId, EmployeeNumber is NOT NULL
     - CK_LostReport_Status (Open, Resolved); CK_FoundItem_Status (Available, Reserved, Returned)
     - CK_Claim_Status (Pending, Approved, Rejected, Closed)
     - CK_Notification_Type (ClaimApproved, ClaimRejected, ClaimClosed)
     - CK_LostReport_NotBlank / CK_FoundItem_NotBlank: LTRIM(RTRIM()) of ItemName, Description, Location <> ''
     - CK_Claim_ProofNotBlank: LTRIM(RTRIM(ProofDetails)) <> ''
     - CK_Claim_Review: (Status IN ('Pending','Closed') AND ReviewedById IS NULL AND ReviewedAt IS NULL) OR (Status IN ('Approved','Rejected') AND ReviewedById IS NOT NULL AND ReviewedAt IS NOT NULL)
   - Indexes:
     - UX_User_StudentId UNIQUE WHERE StudentId IS NOT NULL
     - UX_User_EmployeeNumber UNIQUE WHERE EmployeeNumber IS NOT NULL
     - AuthorizedOfficer.EmployeeNumber UNIQUE
     - UX_Claim_OnePendingPerStudentItem UNIQUE (FoundItemId, ClaimantId) WHERE Status = 'Pending'
     - UX_Claim_OneApprovedPerItem UNIQUE (FoundItemId) WHERE Status = 'Approved'
     - UQ_Claim_ClaimId_ClaimantId UNIQUE (ClaimId, ClaimantId) (alternate key)
     - UX_Handover_ClaimId UNIQUE; UX_Notification_ClaimId UNIQUE
     - IX_LostReport_OwnerId; IX_FoundItem_Status_DateFound; IX_Claim_FoundItemId; IX_Claim_ClaimantId
     - IX_Notification_Recipient_CreatedAt (RecipientId, CreatedAt DESC) INCLUDE (IsRead)
   - Foreign keys, all with DeleteBehavior.NoAction (no cascades):
     - User.EmployeeNumber -> AuthorizedOfficer.EmployeeNumber (principal key)
     - LostReport.OwnerId, Claim.ClaimantId, Claim.ReviewedById, Handover.OfficerId, Notification.RecipientId -> User.Id
     - Claim.FoundItemId -> FoundItem; Handover.ClaimId -> Claim
     - FK_Notification_ClaimOwner: (ClaimId, RecipientId) -> Claim (ClaimId, ClaimantId)

Done when: the project builds and a migration would produce this schema (do not keep a test migration; TT-04 creates the real one). Explain any constraint EF Core cannot express directly (commit message body).

## LAQ-15 · TT-04 Migration + seed (Mostafa)
1. Create the initial migration "InitialCreate" and review it: every CHECK, index and FK from TT-03 must be in it, and no cascade delete.
2. Seed (in DataAccess/Seed, applied at startup in Development or via HasData — explain your choice):
   - Identity roles: Student, SecurityOfficer (no Admin).
   - AuthorizedOfficer rows: 3–5 sample Employee Numbers with IsRegistered = false.
   - Development-only sample data: a few Found Items in each status and nothing that needs a real user password in source code.
3. Document in README "Getting Started" how to run `dotnet ef database update` against a local SQL Server.

Done when: a clean database created by the migration has all constraints and indexes, and the seed runs twice without duplicating rows.

## LAQ-16 · TT-05 Repositories (Omar)
1. In DataAccess/Repositories/Interfaces define one interface per entity (ILostReportRepository, IFoundItemRepository, IClaimRepository, IHandoverRepository, INotificationRepository, IAuthorizedOfficerRepository) with only the basic methods the next sprints need: GetByIdAsync, Add, Remove where allowed, and simple queries (e.g. FoundItem list with optional status/keyword/location/date-range filters; Claims by item; Notifications by recipient newest first; unread count). No business rules inside repositories.
2. Implement them in DataAccess/Repositories with EF Core (LINQ only, parameterized).
3. Add IUnitOfWork with SaveChangesAsync and BeginTransactionAsync (wrapping the DbContext transaction) so services can run multi-table operations atomically.
4. Register everything in DI (scoped).
5. Add a short docs/patterns.md section: where the Repository pattern is and why it was chosen (for the defense).

Done when: interfaces can be mocked in unit tests and the project builds.

## LAQ-17 · TT-11 Docker Compose (Osama)
1. Add a development Dockerfile for src/Laqeetha.Web and a root docker-compose.yml with two services: web (the app) and db (mcr.microsoft.com/mssql/server, Developer edition, with a named volume).
2. The SA password and connection string come from a .env file that is git-ignored; add .env.example with placeholder values.
3. The web service waits for the db (healthcheck) and applies migrations on startup in Development only.
4. Update README "Getting Started": `cp .env.example .env`, `docker compose up --build`, the URL to open.

Done when: `docker compose up` starts both containers and the home page loads.

## LAQ-18 · TT-12 Test infrastructure (Omar)
Test stack: xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing.
1. Create tests/Laqeetha.Tests (it already has empty Unit/ and Integration/ folders) as a test project referenced from Laqeetha.slnx.
2. Integration harness: a WebApplicationFactory<Program> that points to a separate test SQL Server database (from the docker-compose db service or LocalDB), applies migrations and resets data between tests.
3. Helpers for later sprints: an authenticated HttpClient helper (login cookie), an anti-forgery token helper, and an IClock abstraction (or TimeProvider) registered in DI so tests can control time (needed for the 30-minute idle timeout in TT-07).
4. One sample unit test (a mocked repository) and one sample integration test (GET / returns 200).

Done when: `dotnet test` passes locally with both sample tests.

## LAQ-30 · TT-14 Hosting feasibility spike (Omar) — research, no code
Write docs/decisions/hosting.md comparing free or student-friendly options that can host an ASP.NET Core app AND a SQL Server database for a short demo (for example Azure App Service + Azure SQL free tier / Azure for Students, Render or Railway with a container, MonsterASP.NET or similar .NET hosts). For each: SQL Server support, free limits, HTTPS, whether it sleeps, setup effort. End with a recommendation and a clear flag if SQL Server cannot be hosted for free (that would affect the approved database engine).
Mark every price or limit as "checked on <date>" and list the source links.
