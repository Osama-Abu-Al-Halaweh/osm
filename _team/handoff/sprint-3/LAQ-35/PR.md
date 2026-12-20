## LAQ-35: Mark Lost Report Resolved API

Adds EP-11 `POST /api/lost-reports/{id}/resolve` (owner Student only, anti-forgery, no body): 200 with status Resolved (only Open → Resolved; final), 404, 409 REPORT_RESOLVED if already Resolved, 403 non-owner.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Modified | Adds ResolveAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Modified | ResolveAsync: 404 → 403 → 409, then status Resolved and save. |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Modified | Resolve: POST /api/lost-reports/{id}/resolve, StudentOnly. |
| `tests/Laqeetha.Tests/Integration/ResolveLostReportTests.cs` | Added | Open → Resolved, again → 409, after Resolved edit and delete → 409 and nothing changes, 403 non-owner and Officer, 404, 401, 400 without anti-forgery. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceResolveTests.cs` | Added | Unit tests with mocks: Open becomes Resolved; already Resolved → 409 and nothing saved. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 165 tests (integration tests on the docker compose SQL Server).
