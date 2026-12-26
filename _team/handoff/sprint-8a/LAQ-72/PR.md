Title: LAQ-72: Production multi-stage Dockerfile and secrets via .env

## LAQ-72: Production multi-stage Dockerfile and secrets via .env

The Dockerfile is now a multi-stage build: the SDK image restores and publishes in Release, and the final image has only the ASP.NET Core
runtime and the published files. It runs as the non-root user on port 8080. The image went from 2.31 GB to 454 MB. `docker compose up
--build` still starts everything in Development with sample data. The new setting `Database:MigrateOnStartup` (default false) applies the
migrations in other environments, never the sample data.

### Files

| File | Change | What it does |
|---|---|---|
| `.env.example` | Modified | Every variable with a short comment: local development, production and tests. No real values. |
| `src/Laqeetha.Web/.dockerignore` | Modified | Also keeps .env files out of the image. |
| `src/Laqeetha.Web/Dockerfile` | Modified | Stage 1 (sdk:10.0) builds, stage 2 (aspnet:10.0) runs as the non-root user. |
| `src/Laqeetha.Web/Program.cs` | Modified | Migrates in Development, or when Database:MigrateOnStartup is true. Sample data only in Development. |
| `src/Laqeetha.Web/appsettings.json` | Modified | The default value: Database:MigrateOnStartup = false. |
| `tests/Laqeetha.Tests/Integration/MigrateOnStartupTests.cs` | Added | true: tables and roles, no sample items. false or not set: the database is not touched. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- The code format check passes (`dotnet format --verify-no-changes`).
- `dotnet test` passes: 532 tests (integration tests on the docker compose SQL Server).
- The final image runs in Production with a separate database: the home page, registration and login work, and there are no sample items.
- No secret in the repository or its history. Existing `.env` files keep working (no new required variable).
