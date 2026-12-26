# Laqeetha

**Campus Lost & Found System for Palestine Polytechnic University (PPU)**

Course: Software Engineering Laboratory · Track B: Web Application

**Live application: https://laqeetha.onrender.com**
(free hosting: after 15 minutes without visitors, the first page takes about one minute)

> **Current status: Phase 4 (deployment and final defense), in progress.**
> The application is implemented, tested and deployed.

## Purpose

Lost items on campus are currently reported through informal channels such as WhatsApp and Facebook. Posts get lost, ownership is not verified, and there is no record of who received what.

Laqeetha is a simplified laboratory prototype that replaces these channels with one organized process: students report lost items and browse items held by Security, students submit ownership claims with proof details, and Security Officers review claims and record the handover.

## Actors

| Actor | Main capabilities |
|---|---|
| **Student** | Register and log in, report lost items, browse and search available found items, submit claims, track claims, read in-app notifications |
| **Security Officer** | Register (authorized Employee Number required) and log in, manage found items, review claims, approve or reject claims, record handovers |

There is no Administrator role.

## What is implemented

- **Accounts:** registration for both roles, login with a secure cookie, logout, 30-minute inactivity limit, role-based access.
- **Lost Reports:** a Student creates, edits, deletes and resolves their own reports. Officers read all reports.
- **Found Items:** Officers add, edit and delete items. Students search the available items by keyword, location and date.
- **Claims:** a Student claims an item with proof details. An Officer approves or rejects. An approval reserves the item and closes the other pending claims.
- **Handover:** the Officer confirms the identity of the student and records the handover.
- **Notifications:** a Student is notified when a claim is approved, rejected or closed.
- **API:** 26 endpoints under `/api/...`, used by all pages.

## Technology Stack

| Area | Technology | Status |
|---|---|---|
| Language and framework | C#, ASP.NET Core MVC on .NET 10 | In use |
| Database | SQL Server | In use |
| ORM | Entity Framework Core (code-first migrations) | In use |
| User store | ASP.NET Core Identity (roles: Student, SecurityOfficer) | In use |
| Authentication | ASP.NET Core Cookie Authentication | In use |
| Frontend | Razor Views with the JavaScript Fetch API calling `/api/...` | In use |
| Design patterns | Repository, Factory ([docs/patterns.md](docs/patterns.md)) | In use |
| Tests | xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing | In use |
| Containers | Multi-stage Dockerfile, Docker Compose for local development | In use |
| CI/CD | GitHub Actions: format check, build, tests, deployment | In use |
| Hosting | Render (application) and MonsterASP.NET (SQL Server) | In use |

## Architecture

A single deployable ASP.NET Core application organized as a layered architecture:

- **Presentation:** MVC controllers and Razor Views (page shells) and API controllers under `/api/...`
- **Business:** services that enforce the Business Rules, and `NotificationFactory`
- **Data Access:** EF Core `DbContext` and repositories
- **Database:** SQL Server

Each layer uses only the layer below it.

## Repository Structure

```
.github/workflows/    CI and deployment
docs/                 API documentation, patterns, decisions, deployment, verification results
src/Laqeetha.Web/     The web application
tests/Laqeetha.Tests/ Unit and integration tests
```

## Documentation

| Document | Content |
|---|---|
| [docs/api/README.md](docs/api/README.md) | API documentation: a Postman collection with all 26 endpoints and a walkthrough |
| [docs/deployment.md](docs/deployment.md) | How the live application is set up, deployed, checked and rolled back |
| [docs/decisions/hosting.md](docs/decisions/hosting.md) | Why these hosting services were chosen |
| [docs/patterns.md](docs/patterns.md) | The Repository and Factory patterns |
| [docs/verification/tt-20-results.md](docs/verification/tt-20-results.md) | Verification: search time, browsers, live site, tests for every Business Rule |
| [docs/verification/tt-23-results.md](docs/verification/tt-23-results.md) | Verification: access matrix, plain text input, usability |

Jira board: https://osamahalaweh0.atlassian.net/jira/software/projects/LAQ/boards/1 (project key `LAQ`)

## Run it on your PC

You need Git and Docker. For development without Docker you also need the .NET 10 SDK and a SQL Server.

### With Docker Compose (recommended)

Docker Compose starts two containers: `web` (the application) and `db` (SQL Server 2022 Developer edition, data kept in a named volume).

1. Create your local settings file and choose a password (replace the placeholder in both lines of `.env`):

   ```
   cp .env.example .env
   ```

   On Windows PowerShell: `Copy-Item .env.example .env`. The `.env` file is git-ignored; never commit it.

2. Build and start the stack:

   ```
   docker compose up --build
   ```

   The web container waits until SQL Server is healthy, then applies the migrations and adds the sample found items (Development environment only).

3. Open http://localhost:8080

To register a Security Officer, use one of the sample Employee Numbers `EMP1001` to `EMP1004`. Each number works once.

Stop with `Ctrl+C` (or `docker compose down`). `docker compose down -v` also deletes the database volume.

### Without Docker

1. Install the EF Core command-line tool (once):

   ```
   dotnet tool install --global dotnet-ef
   ```

2. The default connection string (`src/Laqeetha.Web/appsettings.Development.json`) uses a local SQL Server with Windows authentication:

   ```
   Server=localhost;Database=LaqeethaDb;Trusted_Connection=True;TrustServerCertificate=True
   ```

   If your SQL Server is different (another instance name, or a user and password), do not edit the file.
   Set the environment variable `ConnectionStrings__DefaultConnection` in your terminal instead, for example in PowerShell:

   ```
   $env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=LaqeethaDb;User Id=sa;Password=<your password>;TrustServerCertificate=True"
   ```

3. Create the database and apply all migrations:

   ```
   cd src/Laqeetha.Web
   dotnet ef database update
   ```

   The migrations also insert the roles (`Student`, `SecurityOfficer`) and the sample Employee Numbers.

4. Run the application, and open the address that it prints:

   ```
   dotnet run
   ```

   In the Development environment the application also applies any missing migrations on startup and adds sample found items (only when the table is empty).

## Tests

540 automated tests: unit tests with mocked repositories, and integration tests that run the whole application with a real SQL Server.

The integration tests need a SQL Server and their own database. The database name must contain `Test`, because the tests delete data.
With the `db` container, in PowerShell:

```
docker compose up -d db
$env:ConnectionStrings__TestConnection = "Server=localhost,1433;Database=LaqeethaTestDb;User Id=sa;Password=<your password>;TrustServerCertificate=True"
dotnet test
```

Code format check (the same as in CI). Without `--verify-no-changes` it fixes the files:

```
dotnet format Laqeetha.slnx --verify-no-changes --exclude src/Laqeetha.Web/DataAccess/Migrations
```

## CI and CD

The workflow is [.github/workflows/ci.yml](.github/workflows/ci.yml).

| Event | What runs |
|---|---|
| Every push and every Pull Request | Job `build-and-test`: restore, code format check, build, and all tests with a SQL Server 2022 service container |
| Merge to `main` | `build-and-test`, then the job `deploy`: it deploys this commit to Render and waits until https://laqeetha.onrender.com/health shows it |

A Pull Request may be merged into `main` only when `build-and-test` is green (NFR-10). If a test fails, nothing is deployed.
The password in the workflow is a throwaway value for the CI container. The real secrets are stored in GitHub and Render, never in the repository.

## Team Workflow

- No direct pushes to `main`. Changes go through Pull Requests with at least one peer review.
- Branch names include the Jira issue key: `feature/LAQ-<number>-short-description`.
- Commit messages start with the Jira issue key: `LAQ-<number>: short description`.
- Every member commits only from their own personal GitHub account.

*The Jira project key is `LAQ`. Replace `<number>` with the actual issue number assigned by Jira.*

## Team (Section 2)

| Name | Role |
|---|---|
| Osama Abu Al-Halaweh | Team leader and spokesperson |
| Mostafa Al-Natsheh | Member |
| Omar Ahmad Khamaiseh | Member |

## Roadmap

| Phase | Focus | Status |
|---|---|---|
| 1 | Project proposal | Done |
| 2 | SRS, GitHub, Jira setup | Done |
| 3 | Implementation, design patterns, tests, local Docker | Done |
| 4 | CI/CD, cloud deployment, API documentation, final defense | In progress |
