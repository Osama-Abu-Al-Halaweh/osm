Title: LAQ-68: Approve Claim action

## LAQ-68: Approve Claim action

Adds the Approve action to PG-13 /Claims/Review/{id}, in the place marked in US-19. The decision section shows only while the claim is
Pending. Approve asks for a confirmation, calls EP-21, shows a success message and refreshes the details (Approved, item Reserved). A
conflict shows the API message (CLAIM_NOT_PENDING or ITEM_NOT_AVAILABLE) with refreshed details. Data and messages are inserted as text
only.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml` | Modified | The decision section with the Approve Claim button. |
| `src/Laqeetha.Web/wwwroot/js/claim-review-details.js` | Modified | Shows the actions for Pending only; confirm, EP-21, message, refresh; buttons off while sending. |
| `tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs` | Modified | Checks the Approve button, the confirmation, EP-21, the messages and no innerHTML. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 472 tests (integration tests on the docker compose SQL Server).
