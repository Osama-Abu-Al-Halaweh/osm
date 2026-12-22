## LAQ-45: Browse, search and filter Found Items API

Adds EP-13 `GET /api/found-items?keyword=&location=&dateFrom=&dateTo=` and EP-14 `GET /api/found-items/{id}`. Filters combine (case-insensitive "contains", inclusive dates). Students only see Available items (404 for any other item); Officers see every status plus `createdAt`.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/FoundItemSearchRequest.cs` | Added | EP-13 query values: keyword, location, dateFrom, dateTo. Dates are read as text and checked by the service. |
| `src/Laqeetha.Web/Business/Services/FoundItemService.cs` | Modified | SearchAsync (date checks; Students: Available only; Officers: all statuses) and GetByIdAsync (404 when missing, and for a Student when not Available). |
| `src/Laqeetha.Web/Business/Services/Interfaces/IFoundItemService.cs` | Modified | Adds SearchAsync and GetByIdAsync. |
| `src/Laqeetha.Web/Controllers/Api/FoundItemsController.cs` | Modified | EP-13 GET /api/found-items and EP-14 GET /api/found-items/{id} for any logged-in user. |
| `tests/Laqeetha.Tests/Integration/BrowseFoundItemsTests.cs` | Added | Student only Available; Officer all statuses; Student response shape (US-12 AC-3); case-insensitive keyword; combined filters; empty list 200; invalid dates 400; 404 rules; 401. |
| `tests/Laqeetha.Tests/Unit/FoundItemServiceSearchTests.cs` | Added | Unit tests: the filters and the status passed to the repository, date validation, 404 rules. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 231 tests (integration tests on the docker compose SQL Server).
