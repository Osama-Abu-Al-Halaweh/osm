## LAQ-48: Edit Lost Report form

Adds PG-07 `/LostReports/Edit/{id}` (Student only), reusing the create form: loads the report with EP-08 and saves with EP-09. A Resolved report shows the REPORT_RESOLVED message and cannot be edited. My Lost Reports gets an Edit link for Open reports.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/LostReportsController.cs` | Modified | Adds the Edit(id) action (StudentOnly). |
| `src/Laqeetha.Web/Views/LostReports/Edit.cshtml` | Added | PG-07 edit page shell: the shared form with data-report-id. |
| `src/Laqeetha.Web/Views/LostReports/My.cshtml` | Modified | Adds the Actions column. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Row action button styles. |
| `src/Laqeetha.Web/wwwroot/js/lost-report-form.js` | Modified | Edit mode: loads EP-08, saves with EP-09; a Resolved report shows the REPORT_RESOLVED message with the form disabled. |
| `src/Laqeetha.Web/wwwroot/js/my-lost-reports.js` | Modified | Edit link for Open reports only. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Modified | Adds the Edit page tests. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 271 tests (integration tests on the docker compose SQL Server).
