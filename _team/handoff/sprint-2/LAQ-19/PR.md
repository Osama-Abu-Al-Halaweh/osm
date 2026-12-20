## LAQ-19: Cookie auth, anti-forgery and 30-minute idle timeout

Configures one ASP.NET Core Identity application cookie for pages and /api, the 30-minute idle timeout on the controllable clock, JSON 401/403 for /api, and anti-forgery validation on every POST, PUT and DELETE.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/Api/AntiforgeryErrorFilter.cs` | Added | Turns a failed anti-forgery check on /api into 400 `INVALID_ANTIFORGERY_TOKEN` (JSON) instead of an empty 400. |
| `src/Laqeetha.Web/Controllers/HomeController.cs` | Modified | Adds the AccessDenied action: the 403 page for logged-in users without the right role. |
| `src/Laqeetha.Web/Program.cs` | Modified | Identity with ONE application cookie (HttpOnly, Secure, SameSite=Lax, session cookie), 30-minute sliding idle timeout renewed on every request, 401/403 JSON for /api and redirects for pages, global anti-forgery validation with the RequestVerificationToken header, UseAuthentication, HTTPS redirection and HSTS outside Development. |
| `src/Laqeetha.Web/Views/Home/AccessDenied.cshtml` | Added | Simple 'Access denied' page. |
| `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | Adds the `RequestVerificationToken` meta tag; page JavaScript sends it in the header on POST, PUT and DELETE. |
| `tests/Laqeetha.Tests/Integration/AuthenticationHelper.cs` | Modified | Test client uses https://localhost, because the Secure cookie is only sent over HTTPS. |
| `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Added | Tests: 401 JSON (no redirect) without a cookie, 400 without the anti-forgery header, cookie flags, and the idle timeout at 29 and just over 30 minutes with the test clock. |
| `tests/Laqeetha.Tests/Integration/LaqeethaWebApplicationFactory.cs` | Modified | Adds the test project's controllers (test-only endpoints) to the application under test. |
| `tests/Laqeetha.Tests/Integration/TestEndpointsController.cs` | Added | Test-only endpoints (exist only in the test project): a protected GET, an anonymous POST and a sign-in helper, because no real endpoint exists yet. |
| `tests/Laqeetha.Tests/Integration/TestUsers.cs` | Added | Creates test users directly through Identity's UserManager. |
| `src/Laqeetha.Web/Controllers/Api/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 9 tests (integration tests on the docker compose SQL Server).
