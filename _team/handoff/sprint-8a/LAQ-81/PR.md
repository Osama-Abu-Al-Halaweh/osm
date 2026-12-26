Title: LAQ-81: Reject emails with characters not allowed in user names

## LAQ-81: Reject emails with characters not allowed in user names

Registration returned 500 for emails such as `o'brien@ppu.edu`, because the email is also the user name and ASP.NET Core Identity refuses
some characters in it. The validation step now checks the email against `AllowedUserNameCharacters` on both registration endpoints and
returns 400 `VALIDATION_FAILED` on `email`, together with the password errors. The allowed characters, the check order and the generic
`REGISTRATION_REJECTED` answer are not changed.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/verification/tt-23-results.md` | Modified | Keeps the original failed result as history and adds that LAQ-81 fixed it, with the test names. |
| `src/Laqeetha.Web/Business/Services/AuthService.cs` | Modified | One validation step for the email characters and the password, before the other checks. |
| `tests/Laqeetha.Tests/Integration/RegisterOfficerTests.cs` | Modified | Three bad emails give 400 and the Employee Number stays free; email and password errors together. |
| `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Modified | Three bad emails give 400 and no user is created; email and password errors together. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- The code format check passes (`dotnet format --verify-no-changes`).
- `dotnet test` passes: 527 tests (integration tests on the docker compose SQL Server).
- Browser check: `o'brien@ppu.edu` shows the message next to the Email field on both forms, and a normal email still works.
