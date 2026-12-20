# Laqeetha

**Campus Lost & Found System for Palestine Polytechnic University (PPU)**

Course: Software Engineering Laboratory · Track B: Web Application

> **Current status: Phase 2 (Requirements, Design, and Repository Setup).**
> Nothing is implemented yet. The repository contains the planned folder structure and documentation only.

## Purpose

Lost items on campus are currently reported through informal channels such as WhatsApp and Facebook. Posts get lost, ownership is not verified, and there is no record of who received what.

Laqeetha is a simplified laboratory prototype that replaces these channels with one organized process: students report lost items and browse items held by Security, students submit ownership claims with proof details, and Security Officers review claims and record the handover.

## Actors

| Actor | Main capabilities |
|---|---|
| **Student** | Register and log in, report lost items, browse and search available found items, submit claims, track claims, read in-app notifications |
| **Security Officer** | Register (authorized Employee Number required) and log in, manage found items, review claims, approve or reject claims, record handovers |

There is no Administrator role.

## Technology Stack

| Area | Technology | Status |
|---|---|---|
| Language and framework | C#, ASP.NET Core MVC | Approved |
| Database | SQL Server | Approved |
| ORM | Entity Framework Core | Approved |
| User store | ASP.NET Core Identity (roles: Student, SecurityOfficer) | Approved |
| Authentication | ASP.NET Core Cookie Authentication | Approved |
| Frontend | Razor Views with the JavaScript Fetch API calling `/api/...` | Approved |
| Design patterns | Repository, Factory | Planned |
| Containerization | Docker Compose (Phase 3), multi-stage Dockerfile (Phase 4) | Planned |
| CI/CD | GitHub Actions | CI (build + tests) in use; deployment planned (Phase 4) |

## Architecture (planned)

A single deployable ASP.NET Core application organized as a layered architecture:

- **Presentation:** MVC controllers and Razor Views (page shells) and API controllers under `/api/...`
- **Business:** services that enforce the Business Rules, and `NotificationFactory`
- **Data Access:** EF Core `DbContext` and repositories
- **Database:** SQL Server

The full design is in `docs/`.

## Repository Structure

```
docs/       SRS, diagrams, API specification, Jira screenshots
src/        Laqeetha.Web (the web application)
tests/      Unit and integration tests
```

## Documentation

- SRS: `docs/srs/`
- Diagrams: `docs/diagrams/`
- API specification: `docs/api/`
- Jira board: https://osamahalaweh0.atlassian.net/jira/software/projects/LAQ/boards/1?filter=&groupBy=none
- Jira Project Key: `LAQ`

## Getting Started

Prerequisites for development:
- Git
- .NET 10 SDK 
- Docker (Phase 3)

### Run everything with Docker Compose (recommended)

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

   The web container waits until SQL Server is healthy, then applies the migrations and adds the sample data (Development environment only).

3. Open http://localhost:8080

Stop with `Ctrl+C` (or `docker compose down`). `docker compose down -v` also deletes the database volume.

### Create the database with a local SQL Server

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

   The migration also inserts the roles (`Student`, `SecurityOfficer`) and sample authorized Employee Numbers.

4. Run the application:

   ```
   dotnet run
   ```

   In the Development environment the application also applies any missing migrations on startup and adds sample found items (only when the table is empty).

## CI: tests must pass before merging into main (NFR-10)

The GitHub Actions workflow `.github/workflows/ci.yml` runs on every push and every pull request:
checkout, set up .NET 10, `dotnet restore`, `dotnet build --no-restore` and `dotnet test --no-build`.
The integration tests use a SQL Server 2022 service container inside the CI job (throwaway password, not a real secret).
There is no linter and no deployment step yet (Phase 4).

A pull request may be merged into `main` only when the CI check is green.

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
| 1 | Project proposal | Approved |
| 2 | SRS, GitHub, Jira setup | In progress |
| 3 | Implementation, design patterns, tests, local Docker | Planned |
| 4 | CI/CD, cloud deployment, API documentation, final defense | Planned |
