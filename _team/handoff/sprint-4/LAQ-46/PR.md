## LAQ-46: Create Lost Report page

Adds PG-07 `/LostReports/Create` (Student only): the form sends the report to EP-05 through `api.js`. Errors appear next to the field; on success the form is cleared and a success message is shown.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/LostReportsController.cs` | Added | MVC page controller for Lost Reports: Create action (StudentOnly). |
| `src/Laqeetha.Web/Views/LostReports/.gitkeep` | Deleted | Deleted: placeholder removed, the folder now has real files. |
| `src/Laqeetha.Web/Views/LostReports/Create.cshtml` | Added | PG-07 create page shell using the shared form partial. |
| `src/Laqeetha.Web/Views/LostReports/_LostReportForm.cshtml` | Added | Shared Lost Report fields (create and edit), each with an error place next to it. |
| `src/Laqeetha.Web/wwwroot/js/lost-report-form.js` | Added | Sends the form to EP-05 with api.js; errors next to the fields; success message. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Added | Page tests: role requirement (login redirect, access denied) and the create form fields. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 265 tests (integration tests on the docker compose SQL Server).
