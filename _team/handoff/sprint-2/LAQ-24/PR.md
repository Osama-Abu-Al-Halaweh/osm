## LAQ-24: Register Security Officer API

Adds EP-02 `POST /api/auth/register/officer` with the exact check order: validation (400), BR-01 Employee Number (the same 400 REGISTRATION_REJECTED for unknown and already registered), BR-02 email (409). User, role and IsRegistered are saved in one transaction.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/RegisterOfficerRequest.cs` | Added | Request body with validation attributes (employeeNumber ≤ 20). |
| `src/Laqeetha.Web/Business/Services/AuthService.cs` | Modified | RegisterOfficerAsync: password policy, BR-01 (same response for unknown and registered numbers), BR-02, then user + SecurityOfficer role + IsRegistered = true in one IUnitOfWork transaction. |
| `src/Laqeetha.Web/Business/Services/Interfaces/IAuthService.cs` | Modified | Adds RegisterOfficerAsync. |
| `src/Laqeetha.Web/Controllers/Api/AuthController.cs` | Modified | Adds EP-02 (201). |
| `tests/Laqeetha.Tests/Integration/RegisterOfficerTests.cs` | Added | Tests: 201 and IsRegistered = true, identical 400 body for unknown vs registered numbers, 409 duplicate email, check order, 400 validation, 403 when logged in. |
| `tests/Laqeetha.Tests/Unit/AuthServiceRegisterOfficerTests.cs` | Added | Unit tests with Moq: a failed role assignment saves and commits nothing; success saves and commits. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 55 tests (integration tests on the docker compose SQL Server).
