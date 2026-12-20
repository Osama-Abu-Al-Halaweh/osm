## LAQ-41: Access control acceptance tests

Tests only: the US-05 acceptance criteria on the Lost Report endpoints with the FR-05 helper (AC-1 to AC-4), plus the page redirect and access denied checks. The test-only endpoints are removed because real endpoints now cover them.

### Files

| File | Change | What it does |
|---|---|---|
| `tests/Laqeetha.Tests/Integration/AccessAcceptanceTests.cs` | Added | AC-1 unauthenticated → 401 on every protected API; AC-2 another Student's report → 403 without data; AC-3 Student on an Officer-only operation → 403; AC-4 Officer on Student-only operations → 403 and nothing changes; protected page logged out → login; wrong role → access denied. |
| `tests/Laqeetha.Tests/Integration/AccessControlTests.cs` | Modified | The policy tests use the real Lost Report endpoints; the "me" test is removed (ICurrentUser is covered by CurrentUserTests and the create test). |
| `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Modified | Uses /api/lost-reports/my as the protected endpoint. |
| `tests/Laqeetha.Tests/Integration/LaqeethaWebApplicationFactory.cs` | Modified | No longer adds the test project's controllers (the test-only endpoints are gone). |
| `tests/Laqeetha.Tests/Integration/LoginTests.cs` | Modified | Uses /api/lost-reports/my as the protected endpoint. |
| `tests/Laqeetha.Tests/Integration/LogoutTests.cs` | Modified | Uses /api/lost-reports/my as the protected endpoint. |
| `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Modified | Uses /api/lost-reports/my as the protected endpoint. |
| `tests/Laqeetha.Tests/Integration/TestEndpointsController.cs` | Deleted | Deleted: the test-only endpoints are replaced by the real Lost Report endpoints. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 184 tests (integration tests on the docker compose SQL Server).
