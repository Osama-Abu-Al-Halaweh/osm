## LAQ-36: Officer read-only view of all Lost Reports API

Adds EP-07 `GET /api/lost-reports` (Officer only): every report with its owner, newest first. Officers get 403 on edit, delete and resolve.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Modified | Adds GetAllAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Modified | GetAllAsync: every report in the Officer view (with owner). |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Modified | GetAll: GET /api/lost-reports, OfficerOnly. |
| `tests/Laqeetha.Tests/Integration/OfficerLostReportsTests.cs` | Added | Officer sees all with owner (newest first), empty list, Student 403, anonymous 401, Officer write attempts 403 and nothing changes. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceAllReportsTests.cs` | Added | Unit test with a mocked repository: every report has its owner. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 171 tests (integration tests on the docker compose SQL Server).
