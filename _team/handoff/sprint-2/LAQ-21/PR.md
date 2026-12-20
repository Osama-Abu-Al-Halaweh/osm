## LAQ-21: API error format and status code mapping

Adds the one API error body `{ code, message, errors }` (API-D1), the error code constants, and one place that maps problems to responses: validation and malformed JSON (400), business rules (409 by default) and unexpected errors (500 without details).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/ApiError.cs` | Added | The error body `{ code, message, errors }`; errors is null unless the problem is about fields. |
| `src/Laqeetha.Web/Business/DTOs/ErrorCodes.cs` | Added | Constants for all Sprint 2 error codes plus the later business-rule codes. |
| `src/Laqeetha.Web/Business/Services/BusinessRuleException.cs` | Added | Exception a service throws for a broken rule: code, message and optional field errors. |
| `src/Laqeetha.Web/Controllers/Api/AntiforgeryErrorFilter.cs` | Modified | Now returns the shared ApiError body. |
| `src/Laqeetha.Web/Controllers/Api/ApiErrorResponses.cs` | Added | Builds the non-exception error responses: 400 VALIDATION_FAILED with camelCase field errors (no JSON parser details), plus the 401, 403 and anti-forgery bodies. |
| `src/Laqeetha.Web/Controllers/Api/ApiExceptionFilter.cs` | Added | The one handler for exceptions on /api: BusinessRuleException to its status (409 by default), anything else to 500 INTERNAL_ERROR, logged on the server only. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers ApiExceptionFilter and InvalidModelStateResponseFactory; the 401/403 cookie events use ApiError. |
| `tests/Laqeetha.Tests/Unit/ApiErrorMappingTests.cs` | Added | Unit tests for every mapping: validation, malformed JSON, business rule, status codes, 500, pages, anti-forgery. |
| `src/Laqeetha.Web/Business/DTOs/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 28 tests (integration tests on the docker compose SQL Server).
