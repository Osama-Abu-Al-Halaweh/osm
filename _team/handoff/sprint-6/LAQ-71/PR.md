Title: LAQ-71: Handover page with Confirm Recipient Identity

## LAQ-71: Handover page with Confirm Recipient Identity

Adds PG-14 /Handovers/Create/{claimId} (Officers only) with EP-20 and EP-26. It shows the recipient read-only (name and Student ID), the
item and the statuses. Complete Handover stays disabled until Confirm Recipient Identity is pressed; then it sends { claimId,
identityConfirmed: true } and shows the success message with refreshed details (item Returned). The API still enforces the rule. PG-13 links
to PG-14 for an Approved claim while its item is Reserved.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/HandoversController.cs` | Added | Create(claimId) for /Handovers/Create/{claimId}, OfficerOnly. |
| `src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml` | Modified | Handover section with the Record Handover link (PG-13). |
| `src/Laqeetha.Web/Views/Handovers/Create.cshtml` | Added | Page shell: read-only recipient; Confirm button; Complete button disabled at first. |
| `src/Laqeetha.Web/wwwroot/js/claim-review-details.js` | Modified | Shows the handover section for Approved claims, the link only while Reserved. |
| `src/Laqeetha.Web/wwwroot/js/handover-create.js` | Added | EP-20 as text; Confirm enables Complete; EP-26 { claimId, identityConfirmed }. |
| `tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs` | Modified | Checks the handover link on PG-13 for Approved claims only. |
| `tests/Laqeetha.Tests/Integration/HandoverPageTests.cs` | Added | Page and roles; disabled Complete; script sends no Student ID; no innerHTML. |
| `src/Laqeetha.Web/Views/Handovers/.gitkeep` | Deleted | Removed: the folder now has a real file. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 484 tests (integration tests on the docker compose SQL Server).
