## LAQ-32: List own Lost Reports API

Adds EP-06 `GET /api/lost-reports/my` (Student only): 200 `{ "items": [...] }` with only the caller's reports, newest first; none gives `"items": []`.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/ListResponse.cs` | Added | The { items } shape used by every list response (no pagination). |
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Modified | Adds GetMyReportsAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Modified | GetMyReportsAsync: the caller's reports (ICurrentUser), newest first. |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Modified | GetMine: GET /api/lost-reports/my, StudentOnly. |
| `tests/Laqeetha.Tests/Integration/MyLostReportsTests.cs` | Added | Only own reports with two Students seeded (newest first), empty list, 403 Officer, 401 anonymous. |
| `tests/Laqeetha.Tests/Integration/TestLostReports.cs` | Added | Test helper: creates Lost Reports directly in the test database and reads them back. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceMyReportsTests.cs` | Added | Unit test with a mocked repository: only the caller's reports are requested. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 125 tests (integration tests on the docker compose SQL Server).
