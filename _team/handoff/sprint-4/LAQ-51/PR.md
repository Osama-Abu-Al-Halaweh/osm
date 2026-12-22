## LAQ-51: Officer read-only Lost Reports page

Adds PG-15 `/LostReports/All` (Security Officer only): every report with its owner and status (EP-07) and a read-only details panel (EP-08). No edit, delete or resolve actions.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/LostReportsController.cs` | Modified | Adds the All action (OfficerOnly). |
| `src/Laqeetha.Web/Views/LostReports/All.cshtml` | Added | PG-15 page shell: table with owner and status, read-only details panel. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Details panel styles. |
| `src/Laqeetha.Web/wwwroot/js/officer-lost-reports.js` | Added | Loads EP-07; a View button loads EP-08 into the details panel. Only GET requests. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Modified | Page content; no edit, delete or resolve; anonymous -> login; Student -> access denied. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 277 tests (integration tests on the docker compose SQL Server).
