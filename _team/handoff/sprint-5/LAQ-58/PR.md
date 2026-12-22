TITLE (copy this line only):
LAQ-58: Officer Claims review list and details API

DESCRIPTION (copy everything below this line):
## LAQ-58: Officer Claims review list and details API

Adds EP-19 GET /api/claims?status= (Officers only): every claim, newest first, with the claimant's name and Student ID. The status filter is optional, and an unknown status gets 400. EP-20 now gives Officers the Officer view (claimant and reviewedAt).

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Business/DTOs/ClaimResponse.cs | Modified | Adds claimant and reviewedAt (Officer view only; left out of the JSON when null). |
| src/Laqeetha.Web/Business/DTOs/ClaimantResponse.cs | Added | { firstName, lastName, studentId } of the claimant. |
| src/Laqeetha.Web/Business/Services/ClaimService.cs | Modified | GetAllAsync with the status check. The Officer view in GetAllAsync and GetByIdAsync. |
| src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs | Modified | Adds GetAllAsync. |
| src/Laqeetha.Web/Controllers/Api/ClaimsController.cs | Modified | EP-19 GET /api/claims?status=, OfficerOnly. |
| tests/Laqeetha.Tests/Integration/ClaimsReviewApiTests.cs | Added | Covers: all claims with the claimant; the filter for each status; 400 for an unknown status; empty list; Officer details with proof, item and claimant; the Student view has no claimant; Student 403; 401. |
| tests/Laqeetha.Tests/Unit/ClaimServiceMyClaimsTests.cs | Modified | The test claim now includes its claimant (the Officer view needs it). |
| tests/Laqeetha.Tests/Unit/ClaimServiceReviewTests.cs | Added | Unit tests: the filter passed to the repository, 400 without a query, the Officer view mapping, and the Student view without the Officer fields. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 364 tests (integration tests on the docker compose SQL Server).
