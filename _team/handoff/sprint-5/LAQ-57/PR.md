Title: LAQ-57: List own Claims API

## LAQ-57: List own Claims API

Adds EP-18 GET /api/claims/my (Students only): the caller's own claims, newest first, with the item name, the claim status and the item's
current status. Also adds EP-20 GET /api/claims/{id}: the owner Student or any Officer gets the claim; another Student gets 403 with no
claim data; a missing claim gets 404.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/ClaimService.cs` | Modified | GetMyClaimsAsync and GetByIdAsync (404, then 403 for another Student). |
| `src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs` | Modified | Adds GetMyClaimsAsync and GetByIdAsync. |
| `src/Laqeetha.Web/Controllers/Api/ClaimsController.cs` | Modified | EP-18 GET /api/claims/my (StudentOnly) and EP-20 GET /api/claims/{id} (any logged-in user). |
| `tests/Laqeetha.Tests/Integration/MyClaimsTests.cs` | Added | Own claims only, newest first; empty list; Officer 403 on /my; 401; by id: owner 200, other 403, 404. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceMyClaimsTests.cs` | Added | Unit tests: the caller filter, the mapping, 404, 403, the owner and the Officer. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 339 tests (integration tests on the docker compose SQL Server).
