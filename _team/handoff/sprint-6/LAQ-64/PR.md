Title: LAQ-64: Approve Claim API

## LAQ-64: Approve Claim API

Adds EP-21 POST /api/claims/{id}/approve (Officers only). One transaction whose first statement finds the claim's item and takes the TT-13
item-row lock (LockByClaimIdAsync: a parameterized FromSql join with UPDLOCK, ROWLOCK, HOLDLOCK on the FoundItems row). The claim is read
only after the lock. The claim becomes Approved with the reviewer and time from the session, the item Reserved, every other Pending claim on
the item Closed, and ClaimApproved / ClaimClosed notifications are made by NotificationFactory. All is committed together; 409
CLAIM_NOT_PENDING or ITEM_NOT_AVAILABLE changes nothing.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Factories/NotificationMessages.cs` | Modified | ClaimClosed text: the claim was closed because another claim on the item was approved. |
| `src/Laqeetha.Web/Business/Services/ClaimService.cs` | Modified | ApproveAsync: lock first, 404/409 checks, approve, reserve, close others, notify, commit. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs` | Modified | Adds ApproveAsync. |
| `src/Laqeetha.Web/Controllers/Api/ClaimsController.cs` | Modified | EP-21 POST /api/claims/{id}/approve, OfficerOnly, 200 with the Officer claim view. |
| `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Modified | LockByClaimIdAsync: one FromSql join that locks the claim's item row; needs a transaction. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Modified | Adds LockByClaimIdAsync and its rule (first data access). |
| `tests/Laqeetha.Tests/Integration/ApproveClaimTests.cs` | Added | 200 case; others Closed; 409/404/403/401/400; two approvals; Submit + Approve; waits for lock. |
| `tests/Laqeetha.Tests/Integration/ItemRowLockSession.cs` | Modified | WaitForBlockedRequestsAsync: waits until SQL Server shows N blocked requests (no sleeps). |
| `tests/Laqeetha.Tests/Integration/ItemRowLockTests.cs` | Modified | LockByClaimIdAsync returns the item or null, and takes the same lock as LockByIdAsync. |
| `tests/Laqeetha.Tests/Integration/TestNotifications.cs` | Added | Test helper: reads all notifications. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceApproveTests.cs` | Added | Unit tests: call order (lock first), factory calls, no save on 404/409. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceMyClaimsTests.cs` | Modified | Constructor call: passes the two new mocks. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceReviewTests.cs` | Modified | Constructor call: passes the two new mocks. |
| `tests/Laqeetha.Tests/Unit/ClaimServiceSubmitTests.cs` | Modified | Constructor call: passes the two new mocks. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 410 tests (integration tests on the docker compose SQL Server).
