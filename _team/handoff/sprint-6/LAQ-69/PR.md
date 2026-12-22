Title: LAQ-69: Reject Claim action

## LAQ-69: Reject Claim action

Adds the Reject action next to Approve on PG-13. Reject asks for a confirmation, calls EP-22, shows a success message and refreshes the
details (Rejected; the item does not change). When the claim is no longer Pending the API message (CLAIM_NOT_PENDING) is shown with
refreshed details. Data and messages are inserted as text only.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml` | Modified | Adds the Reject Claim button next to Approve. |
| `src/Laqeetha.Web/wwwroot/js/claim-review-details.js` | Modified | rejectClaim: confirm, EP-22, success or API message, refresh. |
| `tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs` | Modified | Checks the Reject button, its confirmation, EP-22 and the messages. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 473 tests (integration tests on the docker compose SQL Server).
