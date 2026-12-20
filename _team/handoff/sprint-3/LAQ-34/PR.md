## LAQ-34: Delete own Open Lost Report API

Adds EP-10 `DELETE /api/lost-reports/{id}` (owner Student only, anti-forgery): 204 while Open, 404 missing, 409 REPORT_RESOLVED when Resolved (the report remains), 403 for another Student or an Officer.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Modified | Adds DeleteAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Modified | DeleteAsync: 404 → 403 → 409, then remove and save. |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Modified | Delete: DELETE /api/lost-reports/{id}, StudentOnly, 204 No Content. |
| `tests/Laqeetha.Tests/Integration/DeleteLostReportTests.cs` | Added | 204 and deleted, 404, 409 when Resolved (remains), 403 other Student and Officer (remains), 401, 400 without anti-forgery. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceDeleteTests.cs` | Added | Unit tests with mocks: Open is removed and saved; Resolved and non-owner remove nothing. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 155 tests (integration tests on the docker compose SQL Server).
