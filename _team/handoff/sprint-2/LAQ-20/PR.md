## LAQ-20: Password policy validator

Sets the password policy of NFR-02: at least 8 characters with at least one letter and one digit. Identity keeps only the length rule; a custom validator adds the letter-and-digit rule.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/Services/PasswordPolicyValidator.cs` | Added | Custom `IPasswordValidator<User>`: at least one letter AND one digit, with a plain-language message. `ConfigureOptions` sets RequiredLength = 8 and turns off the default rules the SRS does not require. |
| `src/Laqeetha.Web/Program.cs` | Modified | Applies the password options and registers PasswordPolicyValidator in Identity. |
| `tests/Laqeetha.Tests/Unit/PasswordPolicyTests.cs` | Added | Unit tests: "Pass1234" passes; "Pass123", "password", "12345678" and "" fail. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 15 tests (integration tests on the docker compose SQL Server).
