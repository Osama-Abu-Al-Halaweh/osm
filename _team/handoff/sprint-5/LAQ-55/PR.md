Title: LAQ-55: Item-row lock shared by Submit Claim and Approve Claim

## LAQ-55: Item-row lock shared by Submit Claim and Approve Claim

Adds the TT-13 item-row lock: IFoundItemRepository.LockByIdAsync reads a Found Item with SELECT ... WITH (UPDLOCK, ROWLOCK, HOLDLOCK)
through EF Core FromSql, so the id is a SQL parameter. The lock is held until the transaction commits or rolls back. Submit Claim (FR-16)
and Approve Claim (FR-19) call it as the first data access inside their IUnitOfWork transaction.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Modified | LockByIdAsync: parameterized FromSql with UPDLOCK, ROWLOCK, HOLDLOCK; needs a transaction. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Modified | Adds LockByIdAsync and its rule: the first data access inside the transaction. |
| `tests/Laqeetha.Tests/Integration/ItemRowLockSession.cs` | Added | Test helper: own connection and transaction; waits until SQL Server reports a blocked request. |
| `tests/Laqeetha.Tests/Integration/ItemRowLockTests.cs` | Added | The second transaction waits until the first commits (DMV check); other items do not wait. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 295 tests (integration tests on the docker compose SQL Server).
