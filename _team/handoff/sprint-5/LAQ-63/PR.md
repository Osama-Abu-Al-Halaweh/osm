Title: LAQ-63: Claims Review list and Claim details page

## LAQ-63: Claims Review list and Claim details page

Adds two Officer-only pages. PG-12 /Claims/Review lists the claims with a status filter (EP-19). PG-13 /Claims/Review/{id} shows the proof
details, the claimant's name and Student ID (EP-20) and the found item (EP-14). PG-13 has a clearly marked, empty and hidden place for
Approve (US-20) and Reject (US-21); they are not implemented here.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/ClaimsController.cs` | Modified | Review() and ReviewDetails(id), OfficerOnly, routes /Claims/Review and /Claims/Review/{id}. |
| `src/Laqeetha.Web/Views/Claims/Review.cshtml` | Added | List page shell: the Claim Status filter and the table. |
| `src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml` | Added | The claim, the claimant, the found item, and the empty #claim-actions place for Sprint 6. |
| `src/Laqeetha.Web/wwwroot/js/claim-review-details.js` | Added | Reads EP-20, then EP-14, and fills the page as text. Has a marked place for Sprint 6. Sends nothing. |
| `src/Laqeetha.Web/wwwroot/js/claims-review.js` | Added | Calls EP-19 with the chosen status. Shows rows with the claimant and Student ID, and a View link to PG-13. |
| `tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs` | Added | Filter and table; scripts use EP-19, EP-20, EP-14, no POST; empty actions place; roles. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 385 tests (integration tests on the docker compose SQL Server).
