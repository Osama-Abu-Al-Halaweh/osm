## LAQ-38: Security Officer registration form

Enables the Security Officer option on /Account/Register and adds the Officer form (Employee Number). REGISTRATION_REJECTED shows one generic message; a duplicate email and validation errors appear next to the fields.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Views/Account/Register.cshtml` | Modified | Enables the Security Officer option and adds the Officer form: First Name, Last Name, Email, Employee Number, Password. |
| `src/Laqeetha.Web/wwwroot/js/register.js` | Modified | The role selector shows the matching form; the Officer form posts to /api/auth/register/officer. Both forms share one submit function. REGISTRATION_REJECTED shows the one generic API message. |
| `tests/Laqeetha.Tests/Integration/RegisterPageTests.cs` | Modified | Adds a test that the page contains the Officer form and the Employee Number field. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 91 tests (integration tests on the docker compose SQL Server).
