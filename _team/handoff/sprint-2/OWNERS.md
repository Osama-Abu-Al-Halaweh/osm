# Sprint 2 — file owners

Every file added, changed or deleted in sprint 2, in ticket order.
A file changed by several tickets lists all of them in order: each owner copies it only in their own ticket's step.

| # | File | Change | Ticket(s) | Owner(s) |
|---|---|---|---|---|
| 1 | `src/Laqeetha.Web/Controllers/Api/AntiforgeryErrorFilter.cs` | Added → Modified | LAQ-19 → LAQ-21 | Osama → Mostafa |
| 2 | `src/Laqeetha.Web/Controllers/HomeController.cs` | Modified | LAQ-19 | Osama |
| 3 | `src/Laqeetha.Web/Program.cs` | Modified → Modified → Modified → Modified → Modified | LAQ-19 → LAQ-20 → LAQ-21 → LAQ-23 → LAQ-27 | Osama → Osama → Mostafa → Omar → Omar |
| 4 | `src/Laqeetha.Web/Views/Home/AccessDenied.cshtml` | Added | LAQ-19 | Osama |
| 5 | `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | LAQ-19 | Osama |
| 6 | `tests/Laqeetha.Tests/Integration/AuthenticationHelper.cs` | Modified → Modified → Modified | LAQ-19 → LAQ-23 → LAQ-27 | Osama → Omar → Omar |
| 7 | `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Added → Modified → Modified | LAQ-19 → LAQ-23 → LAQ-27 | Osama → Omar → Omar |
| 8 | `tests/Laqeetha.Tests/Integration/LaqeethaWebApplicationFactory.cs` | Modified | LAQ-19 | Osama |
| 9 | `tests/Laqeetha.Tests/Integration/TestEndpointsController.cs` | Added → Modified | LAQ-19 → LAQ-27 | Osama → Omar |
| 10 | `tests/Laqeetha.Tests/Integration/TestUsers.cs` | Added → Modified | LAQ-19 → LAQ-25 | Osama → Osama |
| 11 | `src/Laqeetha.Web/Controllers/Api/.gitkeep` | Deleted | LAQ-19 | Osama |
| 12 | `src/Laqeetha.Web/Business/Services/PasswordPolicyValidator.cs` | Added | LAQ-20 | Osama |
| 13 | `tests/Laqeetha.Tests/Unit/PasswordPolicyTests.cs` | Added | LAQ-20 | Osama |
| 14 | `src/Laqeetha.Web/Business/DTOs/ApiError.cs` | Added | LAQ-21 | Mostafa |
| 15 | `src/Laqeetha.Web/Business/DTOs/ErrorCodes.cs` | Added | LAQ-21 | Mostafa |
| 16 | `src/Laqeetha.Web/Business/Services/BusinessRuleException.cs` | Added | LAQ-21 | Mostafa |
| 17 | `src/Laqeetha.Web/Controllers/Api/ApiErrorResponses.cs` | Added | LAQ-21 | Mostafa |
| 18 | `src/Laqeetha.Web/Controllers/Api/ApiExceptionFilter.cs` | Added | LAQ-21 | Mostafa |
| 19 | `tests/Laqeetha.Tests/Unit/ApiErrorMappingTests.cs` | Added | LAQ-21 | Mostafa |
| 20 | `src/Laqeetha.Web/Business/DTOs/.gitkeep` | Deleted | LAQ-21 | Mostafa |
| 21 | `.github/workflows/ci.yml` | Added | LAQ-22 | Mostafa |
| 22 | `README.md` | Modified | LAQ-22 | Mostafa |
| 23 | `src/Laqeetha.Web/Business/DTOs/RegisterResponse.cs` | Added | LAQ-23 | Omar |
| 24 | `src/Laqeetha.Web/Business/DTOs/RegisterStudentRequest.cs` | Added | LAQ-23 | Omar |
| 25 | `src/Laqeetha.Web/Business/Services/AuthService.cs` | Added → Modified → Modified → Modified | LAQ-23 → LAQ-24 → LAQ-25 → LAQ-26 | Omar → Mostafa → Osama → Osama |
| 26 | `src/Laqeetha.Web/Business/Services/Interfaces/IAuthService.cs` | Added → Modified → Modified → Modified | LAQ-23 → LAQ-24 → LAQ-25 → LAQ-26 | Omar → Mostafa → Osama → Osama |
| 27 | `src/Laqeetha.Web/Controllers/Api/AnonymousOnlyAttribute.cs` | Added | LAQ-23 | Omar |
| 28 | `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Added → Modified → Modified → Modified → Modified | LAQ-23 → LAQ-24 → LAQ-25 → LAQ-26 → LAQ-27 | Omar → Mostafa → Osama → Osama → Omar |
| 29 | `src/Laqeetha.Web/Domain/Entities/AppRole.cs` | Modified | LAQ-23 | Omar |
| 30 | `tests/Laqeetha.Tests/Integration/AntiforgeryHelper.cs` | Modified | LAQ-23 | Omar |
| 31 | `tests/Laqeetha.Tests/Integration/ApiErrorReader.cs` | Added | LAQ-23 | Omar |
| 32 | `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Added → Modified | LAQ-23 → LAQ-27 | Omar → Omar |
| 33 | `src/Laqeetha.Web/Business/Services/Interfaces/.gitkeep` | Deleted | LAQ-23 | Omar |
| 34 | `src/Laqeetha.Web/Business/DTOs/RegisterOfficerRequest.cs` | Added | LAQ-24 | Mostafa |
| 35 | `tests/Laqeetha.Tests/Integration/RegisterOfficerTests.cs` | Added → Modified | LAQ-24 → LAQ-27 | Mostafa → Omar |
| 36 | `tests/Laqeetha.Tests/Unit/AuthServiceRegisterOfficerTests.cs` | Added → Modified | LAQ-24 → LAQ-25 | Mostafa → Osama |
| 37 | `src/Laqeetha.Web/Business/DTOs/LoginRequest.cs` | Added | LAQ-25 | Osama |
| 38 | `src/Laqeetha.Web/Business/DTOs/LoginResponse.cs` | Added | LAQ-25 | Osama |
| 39 | `tests/Laqeetha.Tests/Integration/LoginTests.cs` | Added | LAQ-25 | Osama |
| 40 | `tests/Laqeetha.Tests/Integration/LogoutTests.cs` | Added | LAQ-26 | Osama |
| 41 | `src/Laqeetha.Web/Business/Services/CurrentUser.cs` | Added | LAQ-27 | Omar |
| 42 | `src/Laqeetha.Web/Business/Services/Interfaces/ICurrentUser.cs` | Added | LAQ-27 | Omar |
| 43 | `src/Laqeetha.Web/Controllers/Policies.cs` | Added | LAQ-27 | Omar |
| 44 | `tests/Laqeetha.Tests/Integration/AccessAssertions.cs` | Added | LAQ-27 | Omar |
| 45 | `tests/Laqeetha.Tests/Integration/AccessControlTests.cs` | Added | LAQ-27 | Omar |
| 46 | `tests/Laqeetha.Tests/Unit/CurrentUserTests.cs` | Added | LAQ-27 | Omar |
