# Sprint 2 — Accounts backend

Goal: register, login and logout work through the API with cookie authentication, a 30-minute idle timeout, the password policy,
one error format, the 401/403 policies, and a CI pipeline that runs the tests.
Sprint 2 builds **no pages** (pages are Sprint 3). Everything here is API, configuration and tests.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-19 | TT-07 Cookie auth, anti-forgery, 30-minute idle timeout | Osama | TT-01, TT-04 | `feature/LAQ-19-cookie-auth` |
| 2 | LAQ-20 | TT-08 Password policy validator | Osama | TT-07 | `feature/LAQ-20-password-policy` |
| 3 | LAQ-21 | TT-09 API error format and status code mapping | Mostafa | TT-01 | `feature/LAQ-21-api-errors` |
| 4 | LAQ-22 | TT-16 CI pipeline (build + tests) | Mostafa | TT-12 | `feature/LAQ-22-ci` |
| 5 | LAQ-23 | FR-01 Register Student (API) | Omar | TT-04, 05, 07, 08, 09 | `feature/LAQ-23-register-student` |
| 6 | LAQ-24 | FR-02 Register Security Officer (API) | Mostafa | TT-04, 05, 07, 08, 09 | `feature/LAQ-24-register-officer` |
| 7 | LAQ-25 | FR-03 Log in (API) | Osama | TT-07, TT-09 | `feature/LAQ-25-login` |
| 8 | LAQ-26 | FR-04 Log out (API) | Osama | TT-07 | `feature/LAQ-26-logout` |
| 9 | LAQ-27 | FR-05 Role-based access control, 401/403 | Omar | TT-07, TT-09, TT-12 | `feature/LAQ-27-access-control` |

## API rules (from SRS 3.3 — also apply to every later sprint)
| Rule | Value |
|---|---|
| Base path / format | `/api/...`, JSON, camelCase field names |
| Authentication | Cookie authentication (ASP.NET Core Identity). No JWT, no Authorization header, no token in the body |
| Anti-forgery | Every POST, PUT and DELETE, including login, register and logout, sends the token in the `RequestVerificationToken` header with the anti-forgery cookie. Missing or invalid token → `400 INVALID_ANTIFORGERY_TOKEN` |
| Caller identity | Always from the cookie, never from the request. No request body contains a user ID |
| Error body (API-D1) | `{ "code": "...", "message": "...", "errors": { "field": ["..."] } }`. `errors` is `null` unless the problem is field-level |
| Check order (API-D2) | 1 Authentication → 401 · 2 Anti-forgery → 400 · 3 Role → 403 · 4 Exists → 404 · 5 Ownership → 403 · 6 Validation → 400 · 7 Business rule → 409 |
| Error codes used in Sprint 2 | `VALIDATION_FAILED` 400 · `INVALID_ANTIFORGERY_TOKEN` 400 · `REGISTRATION_REJECTED` 400 · `INVALID_CREDENTIALS` 401 · `UNAUTHENTICATED` 401 (a response, never a redirect) · `FORBIDDEN` 403 · `NOT_FOUND` 404 · `DUPLICATE_VALUE` 409 · `INTERNAL_ERROR` 500 (no internal details) |
| API-D8 | An authenticated user calling register or login → 403 |
| API-D10 | Registration does not log the user in |
| API-D11 | The login response returns the role; the page decides the landing page |

---

## LAQ-19 · TT-07 Cookie auth, anti-forgery, idle timeout (Osama)
Configure ONE cookie authentication scheme (ASP.NET Core Identity application cookie) for pages and /api:
1. Cookie: HttpOnly, SecurePolicy Always, SameSite Lax or Strict, session cookie (not persistent).
2. Idle timeout: ExpireTimeSpan = 30 minutes with SlidingExpiration so every authenticated request renews the window (NFR-03). The clock must come from the controllable time source set up in TT-12 (TimeProvider / IClock) so tests can move time.
3. For paths starting with /api: OnRedirectToLogin returns 401 with the error body { code: "UNAUTHENTICATED", ... } and OnRedirectToAccessDenied returns 403 { code: "FORBIDDEN", ... }. Never redirect for /api. For pages: unauthenticated → redirect to /Account/Login (page comes in Sprint 3); access denied → 403 page.
4. Anti-forgery: AddAntiforgery with HeaderName = "RequestVerificationToken". Validate it on every POST, PUT and DELETE under /api, including login, register and logout. A missing or invalid token returns 400 { code: "INVALID_ANTIFORGERY_TOKEN" }. Provide a way for pages to get a token (meta tag in _Layout, or GET /api/auth/antiforgery). GET requests never change state.
5. Identity roles Student and SecurityOfficer stay as seeded. No JWT anywhere.
6. HTTPS redirection and HSTS outside Development.

Tests (tests/Laqeetha.Tests/Integration):
- Unauthenticated GET to a protected /api endpoint returns 401 JSON, not a redirect (use a small test-only protected endpoint if no real one exists yet; remove it once FR-05 adds real ones).
- POST without the anti-forgery header returns 400 INVALID_ANTIFORGERY_TOKEN.
- With the controllable clock: a request at 29 minutes succeeds and resets the window; a request after just over 30 idle minutes returns 401.

## LAQ-20 · TT-08 Password policy validator (Osama)
1. Identity password options: RequiredLength = 8; turn off the default rules that the SRS does not require (uppercase, non-alphanumeric, unique chars).
2. A custom IPasswordValidator<User>: at least one letter AND at least one digit (NFR-02). Error text in plain language.
3. Hashing only through Identity's password hasher (NFR-01). Passwords are never logged and never returned.
4. Unit tests: "Pass1234" passes; "Pass123" (7 chars), "password" (no digit), "12345678" (no letter) and "" fail.

## LAQ-21 · TT-09 API error format (Mostafa)
1. An ApiError DTO: { code, message, errors } where errors is a dictionary field -> list of messages, or null.
2. One place that maps problems to responses:
   - Model validation failures and malformed JSON -> 400 VALIDATION_FAILED with field errors (ApiBehaviorOptions.InvalidModelStateResponseFactory).
   - Business-rule conflicts -> 409 with a specific code: a small BusinessRuleException(code, message, field?) that services can throw, mapped in one handler.
   - Unexpected exceptions -> 500 INTERNAL_ERROR with no stack trace or internal details in the body (logged server-side only).
3. Constants for all Sprint 2 codes, plus the later codes as constants only: REPORT_RESOLVED, ITEM_NOT_AVAILABLE, ITEM_HAS_CLAIMS, CLAIM_ALREADY_PENDING, CLAIM_NOT_PENDING, CLAIM_NOT_APPROVED, ITEM_NOT_RESERVED, HANDOVER_NOT_CONFIRMED.
4. Follow the check order (API-D2). Make TT-07's 401/403/anti-forgery responses use this same ApiError shape.
5. Unit tests for each mapping.

## LAQ-22 · TT-16 CI pipeline (Mostafa) — minimal version
1. .github/workflows/ci.yml, triggered on every push and every pull request.
2. Steps: checkout, setup .NET 10, dotnet restore, dotnet build --no-restore, dotnet test --no-build.
3. Integration tests need SQL Server: a SQL Server service container (mcr.microsoft.com/mssql/server:2022-latest) with a health check; the test connection string through an environment variable. No real secrets in the file (throwaway SA password used only inside CI, or a GitHub Actions secret).
4. No linter and no deployment (Phase 4).
5. README section: "CI: tests must pass before merging into main (NFR-10)". In the handoff PDF, tell Osama which branch-protection setting to turn on to require this check.

## LAQ-23 · FR-01 Register Student (Omar) — API, service, tests; no page
EP-01: POST /api/auth/register/student. Anonymous; an authenticated caller gets 403 (API-D8). Anti-forgery required.
Request: { "firstName", "lastName", "studentId", "email", "password" }
201 Created: { "userId": 12, "role": "Student" }. No automatic login (API-D10).
Errors: 400 VALIDATION_FAILED (empty field, names ≤ 50, studentId ≤ 20, email ≤ 256, or password policy); 409 DUPLICATE_VALUE field-specific for studentId and/or email.
Rules: thin controller in Controllers/Api; logic in Business/Services (IAuthService / AuthService). UserName = Email. Role Student. EmployeeNumber null. Password stored only as a hash.
Tests: 201 valid; 400 for each empty field and a bad password; 409 duplicate Student ID and duplicate Email (field-specific); 403 when logged in; 400 without anti-forgery.

## LAQ-24 · FR-02 Register Security Officer (Mostafa) — API, service, tests; no page
EP-02: POST /api/auth/register/officer. Anonymous; authenticated caller gets 403. Anti-forgery required.
Request: { "firstName", "lastName", "email", "employeeNumber", "password" }
201 Created: { "userId": 13, "role": "SecurityOfficer" }. No automatic login.
Check order (exactly this):
1. Mandatory fields, lengths and password policy -> 400 VALIDATION_FAILED.
2. Employee Number (BR-01): must exist in AuthorizedOfficer AND IsRegistered = false. If it does not exist OR is already registered, return the SAME response:
   400 { "code": "REGISTRATION_REJECTED", "message": "Registration could not be completed. Please check your details.", "errors": null }. Never reveal which case happened.
3. Email uniqueness (BR-02) -> 409 DUPLICATE_VALUE on email.
Transaction: creating the user, assigning SecurityOfficer and setting IsRegistered = true succeed or fail together (IUnitOfWork from TT-05). StudentId null.
Tests: 201 and IsRegistered becomes true; identical 400 body for unknown vs registered numbers; 409 duplicate email; 400 validation; role assignment failure saves nothing; 403 when logged in.

## LAQ-25 · FR-03 Log in (Osama) — API, service, tests; no page
EP-03: POST /api/auth/login. Anonymous; authenticated caller gets 403. Anti-forgery required.
Request: { "email", "password" }
200 + cookie: { "userId": 12, "firstName": "Sara", "lastName": "Haddad", "role": "Student" } (role Student or SecurityOfficer).
Errors: 400 VALIDATION_FAILED for an empty field; 401 { "code": "INVALID_CREDENTIALS" } with ONE generic message for wrong email or wrong password.
Use SignInManager with the TT-07 scheme (non-persistent). No lockout unless already configured.
Tests: 200 + Set-Cookie; same 401 body for unknown email and wrong password; 400 empty fields; 403 when logged in; the cookie works on a protected endpoint.

## LAQ-26 · FR-04 Log out (Osama) — API, tests; no page
EP-04: POST /api/auth/logout. Authenticated (Student or SecurityOfficer). Anti-forgery required. No body.
204 No Content and the cookie is cleared.
Tests: 204 when logged in; the old cookie then gets 401 on a protected endpoint; unauthenticated call → 401.

## LAQ-27 · FR-05 Role-based access control (Omar)
1. Policies "StudentOnly", "OfficerOnly" and "Authenticated". Register/login anonymous (with the API-D8 403), logout authenticated.
2. Unauthenticated /api -> 401 UNAUTHENTICATED (never a redirect); wrong role -> 403 FORBIDDEN, using TT-07/TT-09.
3. ICurrentUser (UserId, Role, IsStudent, IsOfficer) that reads the caller ONLY from the cookie claims, for ownership checks from Sprint 3 on.
4. A reusable test helper (e.g. AccessAssertions): anonymous -> 401 (where protected), wrong role -> 403. Apply it now to EP-01 to EP-04.
5. Remove the TT-07 test-only endpoint if a real one now covers that test.
