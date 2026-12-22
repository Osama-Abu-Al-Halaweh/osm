Title: LAQ-67: Record Handover API

## LAQ-67: Record Handover API

Adds EP-26 POST /api/handovers { claimId, identityConfirmed } (Officers only). It returns 201 with { id, claimId, officerId, handoverAt }:
the Handover records the claim, the Officer from the session and the time, and the item becomes Returned in the same transaction. The
transaction takes the item-row lock first, so two handovers can never both succeed. 400 HANDOVER_NOT_CONFIRMED unless identityConfirmed is
true; 409 CLAIM_NOT_APPROVED or ITEM_NOT_RESERVED; no Student ID is accepted as input.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/HandoverRequest.cs` | Added | Request { claimId, identityConfirmed }. No Student ID and no Officer ID. |
| `src/Laqeetha.Web/Business/DTOs/HandoverResponse.cs` | Added | Handover shape { id, claimId, officerId, handoverAt }. |
| `src/Laqeetha.Web/Business/Services/HandoverService.cs` | Added | RecordAsync: lock first, 404 / 400 / 409 checks, Handover + item Returned, one commit. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IHandoverService.cs` | Added | Interface of the handover service. |
| `src/Laqeetha.Web/Controllers/Api/ApiExceptionFilter.cs` | Modified | HANDOVER_NOT_CONFIRMED maps to 400. |
| `src/Laqeetha.Web/Controllers/Api/HandoversController.cs` | Added | EP-26 POST /api/handovers, OfficerOnly, 201 with Location. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers IHandoverService -> HandoverService. |
| `tests/Laqeetha.Tests/Integration/RecordHandoverTests.cs` | Added | 201 case; not confirmed 400; 409s; extra ids ignored; two handovers; 404/403/401/400. |
| `tests/Laqeetha.Tests/Unit/ApiErrorMappingTests.cs` | Modified | Mapping cases for HANDOVER_NOT_CONFIRMED, CLAIM_NOT_APPROVED, ITEM_NOT_RESERVED. |
| `tests/Laqeetha.Tests/Unit/HandoverServiceTests.cs` | Added | Unit tests: call order (lock first), each error saves nothing. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 471 tests (integration tests on the docker compose SQL Server).
