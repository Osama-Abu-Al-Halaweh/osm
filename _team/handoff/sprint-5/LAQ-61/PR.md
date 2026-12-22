TITLE (copy this line only):
LAQ-61: Item details page and Claim form

DESCRIPTION (copy everything below this line):
## LAQ-61: Item details page and Claim form

Adds PG-04 /FoundItems/Details/{id} (Students only). It shows the item from EP-14 with only Item Name, Description, Location, Date Found and Status (US-12 AC-3), and a Claim form that posts to EP-17. It shows the Pending success message, the empty-proof error next to the field, and the CLAIM_ALREADY_PENDING and ITEM_NOT_AVAILABLE messages.

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Controllers/FoundItemsController.cs | Modified | Adds the Details(id) action (StudentOnly). |
| src/Laqeetha.Web/Views/FoundItems/Details.cshtml | Added | Details list with the five fields, and the Claim form (proofDetails with its error place and a message place). |
| src/Laqeetha.Web/wwwroot/js/found-item-details.js | Added | Loads EP-14 (404 means not available: no form) and posts the claim to EP-17. Shows success, field errors and API messages as text. |
| tests/Laqeetha.Tests/Integration/FoundItemDetailsPageTests.cs | Added | Checks: only the five labels; the claim form fields; the script uses EP-14 and EP-17 and never createdAt; anonymous users are redirected; an Officer gets access denied. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 373 tests (integration tests on the docker compose SQL Server).
