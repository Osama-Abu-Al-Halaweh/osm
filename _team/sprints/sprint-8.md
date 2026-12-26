# Sprint 8 — CI/CD, production image and API documentation

Part A (this file, handoff `sprint-8a`): the tickets that do not depend on hosting.
Part B (later): LAQ-73 (CD), LAQ-74 (hosting), LAQ-76, LAQ-77, LAQ-78, LAQ-83 (README). Do NOT implement them in Part A.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-80 | Add code format check to CI | Mostafa | LAQ-22, LAQ-79 | `feature/LAQ-80-ci-format` |
| 2 | LAQ-81 | Registration returns 500 for emails with characters not allowed in user names | Omar | LAQ-23, LAQ-24, LAQ-80 | `feature/LAQ-81-email-validation` |
| 3 | LAQ-82 | Add an integration test for the full CRUD lifecycle | Omar | LAQ-31..LAQ-34, FR-12..FR-15, LAQ-80 | `feature/LAQ-82-crud-lifecycle-test` |
| 4 | LAQ-72 | Production multi-stage Dockerfile and secrets via .env | Osama | LAQ-17, LAQ-80 | `feature/LAQ-72-production-docker` |
| 5 | LAQ-75 | API documentation (Postman collection) | Omar | EP-01..EP-26, LAQ-72 | `feature/LAQ-75-postman-collection` |

Rules for every ticket: no new NuGet packages; `dotnet build` with 0 warnings and 0 errors; the format check of LAQ-80; all tests pass.
Test baseline before this sprint: 519 passed, 0 failed.

## LAQ-80 · Add code format check to CI — Mostafa
1. A small `.editorconfig` that matches the style the code already has. No line ending rule: the team works on Windows and CI runs on Linux.
2. A step in `.github/workflows/ci.yml` after Restore: `dotnet format Laqeetha.slnx --verify-no-changes --no-restore`, without the EF Core migrations folder (generated code).
3. Only the formatting changes that are needed to pass, no behaviour change.
   **Measured before the sprint: 1 file changes** (`src/Laqeetha.Web/Controllers/Api/AntiforgeryErrorFilter.cs`, order of the `using` lines). Limit: 15 files, above that stop and ask.

Done when: the check passes on the commit and fails on a badly formatted copy (not committed). Every later ticket passes it too.

## LAQ-81 · Registration returns 500 for emails with characters not allowed in user names — Omar
1. `AuthService`, both registration endpoints: check the email against `UserManager.Options.User.AllowedUserNameCharacters` in the validation step, before the Employee Number and duplicate checks. A bad character gives 400 `VALIDATION_FAILED` with a plain-language message on `email`. If the password is also invalid, return both field errors together.
2. Do not widen the allowed characters. Keep the check order (API-D2) and the generic `REGISTRATION_REJECTED` behaviour.
3. Tests on EP-01 and EP-02 with `o'brien@ppu.edu`, `<script>alert(1)</script>@ppu.edu` and an email with Arabic letters.
4. `docs/verification/tt-23-results.md`: keep the original Failed result as history and add that it was fixed in LAQ-81, with the new test names.

Done when: the three emails give 400 on `email`, no user is created, the Employee Number is still not registered, and a normal email still gives 201.

## LAQ-82 · Add an integration test for the full CRUD lifecycle — Omar
One integration test class that walks Create → Read → Update → Read → Delete → Read (404) through the real API and checks the database after each step: once for a Lost Report (Student) and once for a Found Item (Officer).

Done when: both tests pass against SQL Server.

## LAQ-72 · Production multi-stage Dockerfile and secrets via .env — Osama
1. `src/Laqeetha.Web/Dockerfile`: `sdk:10.0` restores and publishes in Release, `aspnet:10.0` is the final image, non-root user, port 8080. No secrets and no `.env` in the image.
2. `docker compose up --build` still starts the whole stack in Development with migrations and sample data.
3. One setting, `Database:MigrateOnStartup` (default false). When it is true outside Development: apply the migrations only, never the sample data. Test both values.
4. Do NOT turn on `EnableRetryOnFailure`: the services open their own transactions, and EF Core refuses that combination.
5. `.env.example` lists every variable with a short comment. No secret in the repository or its history.

Done when: the final image runs in Production mode with a separate database: the home page opens, registration and login work, no sample items exist. The image size is recorded before and after.

## LAQ-75 · API documentation (Postman collection) — Omar
1. `docs/api/Laqeetha.postman_collection.json` (v2.1) and `docs/api/Laqeetha.postman_environment.json` with a `baseUrl` variable. No real passwords or live URLs.
2. EP-01 to EP-26 in folders by area: purpose, allowed role, headers, request body, saved example responses for success and the main errors.
3. Cookie authentication, no Bearer token. A pre-request script reads the anti-forgery token from the page meta tag and sends `RequestVerificationToken` on POST, PUT and DELETE.
4. A "Walkthrough" folder that runs in order for both roles, with one 401 and one 403 check. Unique emails and Student IDs on each run; the Employee Number is a variable.
5. The authentication cookie is Secure: test over https with a development certificate. Do not weaken the cookie.
6. `docs/api/README.md`: import, set baseUrl, run the walkthrough, publish.

Done when: Newman runs the Walkthrough folder over https with 0 failures.

## Notes for Part B
- LAQ-83 must update these lines of `README.md`, which Part A leaves unchanged: "There is no linter and no deployment step yet (Phase 4)", the `dotnet format` step in the CI list, "multi-stage Dockerfile (Phase 4) — Planned", and the status and roadmap tables.
- LAQ-74: behind a proxy that ends HTTPS, the application needs the forwarded headers configuration.
