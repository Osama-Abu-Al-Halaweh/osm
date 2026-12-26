Title: LAQ-80: Add code format check to CI

## LAQ-80: Add code format check to CI

CI now fails when a C# file does not follow the code style of the project. A small `.editorconfig` holds the style the code already has, and
a new step after Restore runs `dotnet format` in check mode. The EF Core migrations are excluded because they are generated code. There is
no line ending rule, because the team works on Windows and CI runs on Linux. Only one file needed a change (the order of its using lines),
so the behaviour is the same.

### Files

| File | Change | What it does |
|---|---|---|
| `.editorconfig` | Added | The code style: spaces, 4 for C# and 2 for JSON and YAML, final newline, System usings first. |
| `.github/workflows/ci.yml` | Modified | New step "Check code format" after Restore: dotnet format --verify-no-changes, without the migrations folder. |
| `src/Laqeetha.Web/Controllers/Api/AntiforgeryErrorFilter.cs` | Modified | Two using lines changed places. No behaviour change. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- The code format check passes (`dotnet format --verify-no-changes`).
- `dotnet test` passes: 519 tests (integration tests on the docker compose SQL Server).
- The format check passes on this branch, and fails (exit code 2) on a badly indented copy that is not committed.
