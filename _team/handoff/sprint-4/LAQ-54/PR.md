## LAQ-54: Found Items Management list

Replaces the PG-10 `/FoundItems/Manage` placeholder: every found item in Available, Reserved and Returned (EP-13 as Officer) with keyword, location and date-range filters. Each Available row links to the edit page (US-13).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Modified | Updates the comment of the Manage action (no longer a placeholder). |
| `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Modified | PG-10: filters with error places, table and empty state (replaces the placeholder). |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Filter form layout and Found Item status colours. |
| `src/Laqeetha.Web/wwwroot/js/found-items-manage.js` | Added | EP-13 as Officer with only the filters that have a value; errors next to the filter fields; Edit link only for Available. |
| `tests/Laqeetha.Tests/Integration/FoundItemsManagePageTests.cs` | Added | Page content, Edit only for Available, anonymous -> login, Student -> access denied. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 286 tests (integration tests on the docker compose SQL Server).
