TITLE (copy this line only):
LAQ-62: My Claims page

DESCRIPTION (copy everything below this line):
## LAQ-62: My Claims page

Adds PG-05 /Claims/My (Students only): the Student's claims from EP-18, with the item name, proof details, claim status, the item's current status and the date (AC-1, AC-2).

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/Controllers/ClaimsController.cs | Added | Claims page controller with My() (StudentOnly). |
| src/Laqeetha.Web/Views/Claims/.gitkeep | Deleted | Removed: the folder now has a real file. |
| src/Laqeetha.Web/Views/Claims/My.cshtml | Added | My Claims page shell: the table and the empty state. |
| src/Laqeetha.Web/wwwroot/css/site.css | Modified | Colours for the claim statuses (Pending, Approved, Rejected, Closed). |
| src/Laqeetha.Web/wwwroot/js/my-claims.js | Added | Calls EP-18 and shows each claim as text, with both statuses. |
| tests/Laqeetha.Tests/Integration/MyClaimsPageTests.cs | Added | Checks: the table and its headers; the script uses EP-18 and both statuses; anonymous users are redirected; an Officer gets access denied. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 377 tests (integration tests on the docker compose SQL Server).
