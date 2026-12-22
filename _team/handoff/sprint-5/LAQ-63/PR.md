TITLE (copy this line only):
LAQ-63: Claims Review list and Claim details page

DESCRIPTION (copy everything below this line):
## LAQ-63: Claims Review list and Claim details page

Adds two Officer-only pages. PG-12 /Claims/Review lists the claims with a status filter (EP-19). PG-13 /Claims/Review/{id} shows the proof details, the claimant's name and Student ID (EP-20) and the found item (EP-14). PG-13 has a clearly marked, empty and hidden place for Approve (US-20) and Reject (US-21); they are not implemented here.

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Controllers/ClaimsController.cs | Modified | Review() and ReviewDetails(id), OfficerOnly, with the attribute routes /Claims/Review and /Claims/Review/{id}. |
| src/Laqeetha.Web/Views/Claims/Review.cshtml | Added | List page shell: the Claim Status filter and the table. |
| src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml | Added | Details page shell: the claim, the claimant, the found item, and the empty #claim-actions place for Sprint 6. |
| src/Laqeetha.Web/wwwroot/js/claim-review-details.js | Added | Reads EP-20, then EP-14, and fills the page as text. Has a marked place for Sprint 6. Sends nothing. |
| src/Laqeetha.Web/wwwroot/js/claims-review.js | Added | Calls EP-19 with the chosen status. Shows rows with the claimant and Student ID, and a View link to PG-13. |
| tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs | Added | Checks: the filter options and the table; the scripts use EP-19, EP-20 and EP-14 and send no POST; the empty actions place; anonymous users are redirected; a Student gets access denied. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 385 tests (integration tests on the docker compose SQL Server).
