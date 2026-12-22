TITLE (copy this line only):
LAQ-56: Submit Claim API

DESCRIPTION (copy everything below this line):
## LAQ-56: Submit Claim API

Adds EP-17 POST /api/claims (Students only). It runs as one transaction whose first data access is the TT-13 item-row lock. It returns 404 for a missing item, 400 for empty or too long proof details, 409 ITEM_NOT_AVAILABLE and 409 CLAIM_ALREADY_PENDING. Otherwise the claim is saved as Pending for the caller and the item (201). A new claim after a Rejected or Closed claim is accepted while the item is Available.

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Business/DTOs/ClaimRequest.cs | Added | Request body { foundItemId, proofDetails }. No user id: the claimant comes from the cookie. |
| src/Laqeetha.Web/Business/DTOs/ClaimResponse.cs | Added | The Student Claim shape { id, foundItemId, itemName, claimStatus, itemStatus, proofDetails, createdAt }. |
| src/Laqeetha.Web/Business/Services/ClaimService.cs | Added | SubmitAsync: transaction, item-row lock first, then the 404 / 400 / 409 checks, save as Pending, commit. |
| src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs | Added | Interface of the Claim service (SubmitAsync). |
| src/Laqeetha.Web/Controllers/Api/ClaimsController.cs | Added | EP-17 POST /api/claims, StudentOnly, 201 with Location. No business rules here. |
| src/Laqeetha.Web/DataAccess/Repositories/ClaimRepository.cs | Modified | HasPendingClaimAsync (only Pending claims count). |
| src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IClaimRepository.cs | Modified | Adds HasPendingClaimAsync. |
| src/Laqeetha.Web/Program.cs | Modified | Registers IClaimService -> ClaimService. |
| tests/Laqeetha.Tests/Integration/SubmitClaimTests.cs | Added | Covers: 201 Pending linked to the caller and the item; 400 for empty, blank or too long proof and a missing foundItemId; 404; 409 for Reserved and Returned; CLAIM_ALREADY_PENDING; a new claim after Rejected or Closed; the check order; the request waits for the item-row lock; Officer 403; 401; anti-forgery 400. |
| tests/Laqeetha.Tests/Integration/TestClaims.cs | Added | Test helper: adds claims in any status (with a reviewer for Approved and Rejected) and reads them back. |
| tests/Laqeetha.Tests/Unit/ClaimServiceSubmitTests.cs | Added | Unit tests: the call order (transaction, lock, pending check, add, save, commit), and that each 400 / 404 / 409 case saves nothing. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 325 tests (integration tests on the docker compose SQL Server).
