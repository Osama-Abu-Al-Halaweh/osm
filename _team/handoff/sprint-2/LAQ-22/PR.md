## LAQ-22: CI pipeline (build + tests)

Adds the minimal GitHub Actions CI: on every push and pull request it restores, builds and runs all tests against a SQL Server service container. No linter and no deployment (Phase 4).

### Files

| File | Change | What it does |
|---|---|---|
| `.github/workflows/ci.yml` | Added | Workflow: checkout, setup .NET 10, `dotnet restore`, `dotnet build --no-restore`, `dotnet test --no-build`, with a SQL Server 2022 service container (health check) and the test connection string from an environment variable (throwaway CI-only password). |
| `README.md` | Modified | Adds the section "CI: tests must pass before merging into main (NFR-10)" and updates the CI/CD row of the stack table. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 28 tests (integration tests on the docker compose SQL Server).
- The CI workflow ran green on this commit.
