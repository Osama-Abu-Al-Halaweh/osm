## LAQ-49: Delete Lost Report with confirmation

Adds a Delete action with confirmation on My Lost Reports (EP-10). Open reports are removed after confirmation; a Resolved report is rejected with the API message and remains.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Danger (red) button style. |
| `src/Laqeetha.Web/wwwroot/js/my-lost-reports.js` | Modified | Delete button for Open reports: window.confirm, then EP-10; a 409 shows the API message. |
| `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Modified | Checks that the script asks for a confirmation before deleting. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 272 tests (integration tests on the docker compose SQL Server).
