Title: LAQ-65: Reject Claim API

## LAQ-65: Reject Claim API

Adds EP-22 POST /api/claims/{id}/reject (Officers only). The claim becomes Rejected with the reviewer and time from the session, and one
ClaimRejected notification is made by NotificationFactory; the item status does not change. 409 CLAIM_NOT_PENDING when the claim is not
Pending; a Student gets 403. The reject takes the same item-row lock as Approve first and reads the claim after it, so it never overwrites a
claim that an approval closed at the same moment.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/ClaimService.cs` | Modified | RejectAsync: lock first, 404/409 checks, Rejected with reviewer and time, one notification. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs` | Modified | Adds RejectAsync. |
| `src/Laqeetha.Web/Controllers/Api/ClaimsController.cs` | Modified | EP-22 POST /api/claims/{id}/reject, OfficerOnly, 200 with the Officer claim view. |
| `tests/Laqeetha.Tests/Integration/RejectClaimTests.cs` | Added | 200 case; item unchanged; 409/404/403/401/400; never overwrites a claim closed by an approval. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceRejectTests.cs` | Added | Unit tests: call order (lock first), one ClaimRejected notification, no save on 404/409. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 424 tests (integration tests on the docker compose SQL Server).
