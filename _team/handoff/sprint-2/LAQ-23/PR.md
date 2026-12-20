## LAQ-23: Register Student API

Adds EP-01 `POST /api/auth/register/student`: a thin controller action and AuthService with the rules. 201 `{ userId, role }` without automatic login (API-D10); 400 VALIDATION_FAILED; 409 DUPLICATE_VALUE for studentId and/or email; 403 for a logged-in caller (API-D8).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/RegisterResponse.cs` | Added | Response body `{ userId, role }` (201). |
| `src/Laqeetha.Web/Business/DTOs/RegisterStudentRequest.cs` | Added | Request body with validation attributes: required fields, names ≤ 50, studentId ≤ 20, email ≤ 256 and valid. |
| `src/Laqeetha.Web/Business/Services/AuthService.cs` | Added | RegisterStudentAsync: password policy (400), duplicate Student ID / email (409, field-specific), then creates the user (UserName = Email, hashed password) and adds the Student role in one transaction. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IAuthService.cs` | Added | Interface of the account service. |
| `src/Laqeetha.Web/Controllers/Api/AnonymousOnlyAttribute.cs` | Added | Filter: a logged-in caller gets 403 FORBIDDEN (API-D8). Order 1001 keeps the API-D2 check order. |
| `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Added | Thin API controller; EP-01 returns 201 with the response. |
| `src/Laqeetha.Web/Domain/Entities/AppRole.cs` | Modified | Adds the role name constants Student and SecurityOfficer. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers IAuthService / AuthService. |
| `tests/Laqeetha.Tests/Integration/AntiforgeryHelper.cs` | Modified | Adds PostJsonAsync: POST with JSON and a fresh anti-forgery token. |
| `tests/Laqeetha.Tests/Integration/ApiErrorReader.cs` | Added | Reads the `{ code, message, errors }` body in tests. |
| `tests/Laqeetha.Tests/Integration/AuthenticationHelper.cs` | Modified | Adds the shared test sign-in helper. |
| `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Modified | Uses the shared helpers (no behaviour change). |
| `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Added | Tests: 201, 400 for each empty field, long name, malformed JSON and bad password, 409 duplicate Student ID / Email, 403 when logged in, 400 without anti-forgery. |
| `src/Laqeetha.Web/Business/Services/Interfaces/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 41 tests (integration tests on the docker compose SQL Server).
