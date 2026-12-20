## LAQ-40: Logout from the navigation bar

Makes the navigation Logout control work: it posts to EP-04 through api.js and then goes to the login page.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | Loads logout.js after api.js on every page. |
| `src/Laqeetha.Web/wwwroot/js/logout.js` | Added | The Logout button posts to /api/auth/logout, then navigates to /Account/Login. If the session already ended (401), api.js goes to the login page. |
| `tests/Laqeetha.Tests/Integration/LogoutTests.cs` | Modified | Adds AC-2: after logout, a protected page redirects to the login page. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 101 tests (integration tests on the docker compose SQL Server).
