## LAQ-43: Edit Available Found Item API

Adds EP-15 `PUT /api/found-items/{id}` (Security Officer only). Only an Available item can be edited: Reserved or Returned items get 409 `ITEM_NOT_AVAILABLE` and stay unchanged. The update itself is conditional on status Available.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/FoundItemService.cs` | Modified | UpdateAsync: 404 -> 400 -> 409 ITEM_NOT_AVAILABLE, then the conditional update (409 if no row changed). |
| `src/Laqeetha.Web/Business/Services/Interfaces/IFoundItemService.cs` | Modified | Adds UpdateAsync. |
| `src/Laqeetha.Web/Controllers/Api/FoundItemsController.cs` | Modified | EP-15 PUT /api/found-items/{id}, OfficerOnly. |
| `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Modified | UpdateIfAvailableAsync: one UPDATE ... WHERE Status = 'Available' (EF Core ExecuteUpdateAsync, parameterized); false when no row changed. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Modified | Adds UpdateIfAvailableAsync. |
| `tests/Laqeetha.Tests/Integration/EditFoundItemTests.cs` | Added | 200 updated; 409 for Reserved and Returned (unchanged); 400; 404; Student 403; 401; anti-forgery 400; check order. |
| `tests/Laqeetha.Tests/Unit/FoundItemServiceEditTests.cs` | Added | Unit tests: conditional update with trimmed values; 409 when not Available or when no row changed; 404; 400 before 409. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 246 tests (integration tests on the docker compose SQL Server).
