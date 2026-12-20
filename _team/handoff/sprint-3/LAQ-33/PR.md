## LAQ-33: Edit own Open Lost Report API

Adds EP-08 `GET /api/lost-reports/{id}` (owner Student or any Officer; Officers also get "owner") and EP-09 `PUT /api/lost-reports/{id}` (owner Student only, anti-forgery). Check order: 401 → anti-forgery → role → 404 → ownership 403 → 400 → 409 REPORT_RESOLVED.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/LostReportOwnerResponse.cs` | Added | owner { firstName, lastName, studentId } for Officer responses. |
| `src/Laqeetha.Web/Business/DTOs/LostReportResponse.cs` | Modified | Adds the optional owner field; it is left out of the JSON when null, so Student responses have no owner. |
| `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Modified | Adds GetByIdAsync and UpdateAsync. |
| `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Modified | GetByIdAsync and UpdateAsync, with the shared checks FindAsync (404), CheckOwner (403) and CheckOpen (409 REPORT_RESOLVED). |
| `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Modified | GetById (Authenticated) and Update (StudentOnly). |
| `tests/Laqeetha.Tests/Integration/AntiforgeryHelper.cs` | Modified | Adds SendJsonAsync for PUT and DELETE requests with a fresh token. |
| `tests/Laqeetha.Tests/Integration/EditLostReportTests.cs` | Added | GET: owner, Officer with owner, other Student 403 without data, 404, 401. PUT: 200 updated, 404, other Student 403, Officer 403, 400, 409 Resolved, 401, 400 without anti-forgery, and the check order. |
| `tests/Laqeetha.Tests/Unit/LostReportServiceEditTests.cs` | Added | Unit tests with mocks: 404, 403, Officer view with owner, update saves, 409 when Resolved saves nothing, 403 before validation. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 145 tests (integration tests on the docker compose SQL Server).
