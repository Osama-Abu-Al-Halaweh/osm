## LAQ-47: My Lost Reports page

Adds PG-06 `/LostReports/My` (Student only): the student's own reports from EP-06 with their statuses, and an empty state when there are none.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/LostReportsController.cs` | Modified | Adds the My action (StudentOnly). |
| `src/Laqeetha.Web/Views/LostReports/My.cshtml` | Added | PG-06 page shell: table, loading text, empty state, create link. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Table, empty-state and status styles. |
| `src/Laqeetha.Web/wwwroot/js/my-lost-reports.js` | Added | Loads EP-06 and builds the table with textContent only; empty state when there are no reports. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Modified | Adds the My page tests. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 268 tests (integration tests on the docker compose SQL Server).
