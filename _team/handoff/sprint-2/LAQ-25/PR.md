## LAQ-25: Log in API

Adds EP-03 `POST /api/auth/login` with SignInManager and the TT-07 cookie (non-persistent, no lockout). 200 returns `{ userId, firstName, lastName, role }` and the cookie; wrong email and wrong password give the same 401 INVALID_CREDENTIALS.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/LoginRequest.cs` | Added | Request body `{ email, password }` (both required). |
| `src/Laqeetha.Web/Business/DTOs/LoginResponse.cs` | Added | Response body `{ userId, firstName, lastName, role }`. |
| `src/Laqeetha.Web/Business/Services/AuthService.cs` | Modified | LoginAsync: finds the user by email, PasswordSignInAsync (non-persistent, no lockout), one generic 401 message, returns the role. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IAuthService.cs` | Modified | Adds LoginAsync. |
| `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Modified | Adds EP-03 (200). |
| `tests/Laqeetha.Tests/Integration/LoginTests.cs` | Added | Tests: 200 + Set-Cookie for Student and Officer, same 401 body for unknown email and wrong password, 400 empty fields, 403 when logged in, the cookie works on a protected endpoint. |
| `tests/Laqeetha.Tests/Integration/TestUsers.cs` | Modified | Adds CreateOfficerAsync. |
| `tests/Laqeetha.Tests/Unit/AuthServiceRegisterOfficerTests.cs` | Modified | Passes null for the new SignInManager parameter (registration does not use it). |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 62 tests (integration tests on the docker compose SQL Server).
