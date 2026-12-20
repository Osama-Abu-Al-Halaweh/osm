## LAQ-28: NotificationFactory (Factory pattern)

Adds the Factory pattern: `INotificationFactory` / `NotificationFactory` build Notification entities from a Claim and its outcome (ClaimApproved, ClaimRejected, ClaimClosed), and `NotificationMessages` is the one place with the fixed display texts (texts are not stored, API-D6). Documents the pattern in docs/patterns.md.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/patterns.md` | Modified | Adds the Factory pattern section: where it is, how it is used and why we chose it. |
| `src/Laqeetha.Web/Business/Factories/INotificationFactory.cs` | Added | Interface: Create(claim, type) → Notification (used through dependency injection). |
| `src/Laqeetha.Web/Business/Factories/NotificationFactory.cs` | Added | Builds the Notification: RecipientId = Claim.ClaimantId, ClaimId, Type, IsRead = false, CreatedAt (UTC) from TimeProvider; unknown types are refused. |
| `src/Laqeetha.Web/Business/Factories/NotificationMessages.cs` | Added | The fixed display text of each type, including the fixed rejection message; For(type) returns it. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers INotificationFactory (scoped). |
| `tests/Laqeetha.Tests/Unit/NotificationFactoryTests.cs` | Added | Unit tests: the three types (recipient, claim, unread, UTC time), unknown type, and the messages. |
| `src/Laqeetha.Web/Business/Factories/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 193 tests (integration tests on the docker compose SQL Server).
