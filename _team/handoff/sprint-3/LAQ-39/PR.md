## LAQ-39: Login page and role-based landing

Adds PG-02 at /Account/Login (anonymous only). The page posts to EP-03 through api.js and, on 200, navigates by role: Student to /FoundItems, Security Officer to /FoundItems/Manage. Both landing pages exist as placeholders with the right role requirement.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/AccountController.cs` | Modified | Adds the Login action: anonymous only; a logged-in user is redirected to the landing page of their role. |
| `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Added | Index (/FoundItems, StudentOnly) and Manage (/FoundItems/Manage, OfficerOnly). Not logged in: redirect to login; wrong role: access denied page. |
| `src/Laqeetha.Web/Views/Account/Login.cshtml` | Added | Page shell: Email and Password with an error place next to each field. |
| `src/Laqeetha.Web/Views/FoundItems/Index.cshtml` | Added | Placeholder Student landing page (the catalog comes in a later story). |
| `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Added | Placeholder Officer landing page (management comes in a later story). |
| `src/Laqeetha.Web/wwwroot/js/login.js` | Added | Posts to /api/auth/login; on 200 reads "role" and does a full page navigation; 401 INVALID_CREDENTIALS shows one generic message; 400 shows errors next to the fields. |
| `tests/Laqeetha.Tests/Integration/LoginPageTests.cs` | Added | Integration tests: login page shell, redirect when logged in, each landing page opens for its role, redirects to login when anonymous and to access denied for the wrong role. |
| `src/Laqeetha.Web/Views/FoundItems/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 100 tests (integration tests on the docker compose SQL Server).
- Checked once through docker compose at http://localhost:8080 with Edge: register, log in and land on the right page work for both roles (the Secure cookie is accepted on localhost).
