## LAQ-44: Delete Found Item API

Adds EP-16 `DELETE /api/found-items/{id}` (Security Officer only). 204 only when the item is Available and has no Claims in any status; otherwise 409 `ITEM_NOT_AVAILABLE` (checked first) or `ITEM_HAS_CLAIMS`, and nothing is deleted.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/FoundItemService.cs` | Modified | DeleteAsync: 404 -> 409 ITEM_NOT_AVAILABLE -> 409 ITEM_HAS_CLAIMS -> remove and save. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IFoundItemService.cs` | Modified | Adds DeleteAsync. |
| `src/Laqeetha.Web/Controllers/Api/FoundItemsController.cs` | Modified | EP-16 DELETE /api/found-items/{id}, OfficerOnly, 204 No Content. |
| `tests/Laqeetha.Tests/Integration/DeleteFoundItemTests.cs` | Added | 204; 409 ITEM_HAS_CLAIMS for a claim in each status (item and claim remain); ITEM_NOT_AVAILABLE first; 404; Student 403; 401; anti-forgery 400. Claim rows are added directly. |
| `tests/Laqeetha.Tests/Unit/FoundItemServiceDeleteTests.cs` | Added | Unit tests: remove + save; 409 with claims; ITEM_NOT_AVAILABLE before checking claims; 404. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 262 tests (integration tests on the docker compose SQL Server).
