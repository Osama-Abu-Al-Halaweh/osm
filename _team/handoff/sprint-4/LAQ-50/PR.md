## LAQ-50: Mark Lost Report as Resolved

Adds a Mark Resolved action with confirmation on My Lost Reports (EP-11). Resolved reports get no edit, delete or resolve controls.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Secondary (grey) button style. |
| `src/Laqeetha.Web/wwwroot/js/my-lost-reports.js` | Modified | Mark Resolved button with confirmation (EP-11). Resolved rows have no controls. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Modified | Checks the resolve call and that controls are offered for Open reports only. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 273 tests (integration tests on the docker compose SQL Server).
