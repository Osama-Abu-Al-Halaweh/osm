Title: LAQ-82: Add an integration test for the full CRUD lifecycle

## LAQ-82: Add an integration test for the full CRUD lifecycle

Adds one integration test class that follows a single record through its whole life: Create, Read, Update, Read, Delete, Read (404). It uses
the real API with login, cookie and anti-forgery token, and checks the database after each step. One test does it for a Lost Report as a
Student, the other for a Found Item as a Security Officer. Tests only, no application code changed.

### Files

| File | Change | What it does |
|---|---|---|
| `tests/Laqeetha.Tests/Integration/CrudLifecycleTests.cs` | Added | Two tests: the full life of a Lost Report (Student) and of a Found Item (Security Officer). |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- The code format check passes (`dotnet format --verify-no-changes`).
- `dotnet test` passes: 529 tests (integration tests on the docker compose SQL Server).
