## LAQ-27: Role-based access control, 401/403

Adds the policies Authenticated, StudentOnly and OfficerOnly, ICurrentUser that reads the caller only from the cookie claims, and the reusable AccessAssertions test helper applied to EP-01 to EP-04 and to the policies.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/CurrentUser.cs` | Added | Reads UserId and Role from the cookie claims of the current request. |
| `src/Laqeetha.Web/Business/Services/Interfaces/ICurrentUser.cs` | Added | Interface: UserId, Role, IsStudent, IsOfficer (for ownership checks from Sprint 3). |
| `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Modified | Logout now uses the Authenticated policy. |
| `src/Laqeetha.Web/Controllers/Policies.cs` | Added | Policy name constants: Authenticated, StudentOnly, OfficerOnly. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers the three policies, IHttpContextAccessor and ICurrentUser. |
| `tests/Laqeetha.Tests/Integration/AccessAssertions.cs` | Added | Reusable checks: anonymous gets 401 (no redirect), a wrong role gets 403. |
| `tests/Laqeetha.Tests/Integration/AccessControlTests.cs` | Added | Applies AccessAssertions to EP-01 to EP-04 and the three policies; checks ICurrentUser reads the cookie. |
| `tests/Laqeetha.Tests/Integration/AuthenticationHelper.cs` | Modified | Uses the real login: LoginAsStudentAsync / LoginAsOfficerAsync; the test sign-in helper is removed. |
| `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Modified | Uses the real login and register endpoints instead of the test-only POST endpoints. |
| `tests/Laqeetha.Tests/Integration/RegisterOfficerTests.cs` | Modified | The 403 test logs in through the real login. |
| `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Modified | The 403 test logs in through the real login. |
| `tests/Laqeetha.Tests/Integration/TestEndpointsController.cs` | Modified | Test-only POST endpoints removed (real ones cover them); keeps protected, student-only, officer-only and me GET endpoints (no real ones in Sprint 2). |
| `tests/Laqeetha.Tests/Unit/CurrentUserTests.cs` | Added | Unit tests: Student, Officer and anonymous claims. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 82 tests (integration tests on the docker compose SQL Server).
