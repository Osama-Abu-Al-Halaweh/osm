## LAQ-31: Create Lost Report API

Adds EP-05 `POST /api/lost-reports` (Student only, anti-forgery required): 201 with a Location header and the LostReport shape, status Open, owner taken from the cookie. 400 VALIDATION_FAILED for empty fields, text limits and a future date lost, where "today" is the campus date (Asia/Hebron).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/LostReportRequest.cs` | Added | Request body { itemName, description, location, dateLost }. Nullable fields without attributes: the service validates, so the check order stays correct on edit. |
| `src/Laqeetha.Web/Business/DTOs/LostReportResponse.cs` | Added | The LostReport shape { id, itemName, description, location, dateLost, status, createdAt }; createdAt is UTC with "Z". |
| `src/Laqeetha.Web/Business/Services/CampusDate.cs` | Added | CampusDate.Today(TimeProvider): today's date on campus (Asia/Hebron). At 23:30 UTC it is already the next day in Hebron. Reusable for the found item date rule. |
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Added | Interface of the Lost Report rules; CreateAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Added | CreateAsync: BR-05 validation (all field errors together), owner = ICurrentUser, status Open, createdAt from TimeProvider, saved through the repository and unit of work. |
| `src/Laqeetha.Web/Controllers/Api/ApiAuthorizationResultHandler.cs` | Added | Keeps the API-D2 order for role policies: for a wrong role on POST/PUT/DELETE under /api, the anti-forgery token is checked first (400), then 403. |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Added | Thin API controller. Create: POST /api/lost-reports, StudentOnly, returns 201 with Location. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers ILostReportService and ApiAuthorizationResultHandler. |
| `tests/Laqeetha.Tests/Integration/CreateLostReportTests.cs` | Added | 201 + owner from the cookie (an ownerId in the body is ignored), 400 for each empty field, too long name and future date, 403 Officer, 401 anonymous, 400 without anti-forgery, and the check order. |
| `tests/Laqeetha.Tests/Unit/CampusDateTests.cs` | Added | Unit tests: at 23:30 UTC (winter and summer) the campus date is the next day; at noon it is the same day. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceCreateTests.cs` | Added | Unit tests with mocks: owner and status, trimming, one error per empty field, too long text, future date, and the campus date accepted at 23:30 UTC. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 120 tests (integration tests on the docker compose SQL Server).
