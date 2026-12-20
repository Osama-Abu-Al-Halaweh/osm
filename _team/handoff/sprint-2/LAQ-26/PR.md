## LAQ-26: Log out API

Adds EP-04 `POST /api/auth/logout`: authenticated, anti-forgery required, no body. Returns 204 No Content and clears the cookie.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/AuthService.cs` | Modified | LogoutAsync: SignInManager.SignOutAsync clears the cookie. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IAuthService.cs` | Modified | Adds LogoutAsync. |
| `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Modified | Adds EP-04: [Authorize], returns 204 No Content. |
| `tests/Laqeetha.Tests/Integration/LogoutTests.cs` | Added | Tests: 204 and the cookie is cleared, the same client then gets 401, unauthenticated call gets 401. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 65 tests (integration tests on the docker compose SQL Server).
