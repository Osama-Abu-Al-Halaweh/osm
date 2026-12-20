## LAQ-37: Student registration page

Adds PG-01 at /Account/Register (anonymous only) with the role selector and the Student form. The form posts to EP-01 through api.js; errors appear next to the fields and a successful registration goes to the login page (no automatic login).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/AccountController.cs` | Added | MVC controller for the account pages. Register: anonymous only; a logged-in user is redirected to the landing page of their role. |
| `src/Laqeetha.Web/Views/Account/Register.cshtml` | Added | Page shell: role selector (Security Officer enabled by US-02) and the Student form with an error place next to every field. |
| `src/Laqeetha.Web/wwwroot/js/register.js` | Added | Highlights empty mandatory fields, posts to /api/auth/register/student, shows 400/409 errors next to the fields, and on 201 shows "Account created" and goes to the login page. |
| `tests/Laqeetha.Tests/Integration/RegisterPageTests.cs` | Added | Integration tests: the page shell for anonymous users, the redirect when logged in, and that the created account can log in (AC-1). |
| `src/Laqeetha.Web/Views/Account/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 90 tests (integration tests on the docker compose SQL Server).
