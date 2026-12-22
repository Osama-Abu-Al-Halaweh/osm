TITLE (copy this line only):
LAQ-55: Item-row lock shared by Submit Claim and Approve Claim

DESCRIPTION (copy everything below this line):
## LAQ-55: Item-row lock shared by Submit Claim and Approve Claim

Adds the TT-13 item-row lock: IFoundItemRepository.LockByIdAsync reads a Found Item with SELECT ... WITH (UPDLOCK, ROWLOCK, HOLDLOCK) through EF Core FromSql, so the id is a SQL parameter. The lock is held until the transaction commits or rolls back. Submit Claim (FR-16) and Approve Claim (FR-19) call it as the first data access inside their IUnitOfWork transaction.

### Files

| File | Change | What it does |
|---|---|---|
| src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs | Modified | LockByIdAsync: parameterized FromSql with UPDLOCK, ROWLOCK, HOLDLOCK. Refuses to run outside a transaction. |
| src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs | Modified | Adds LockByIdAsync and its rule: the first data access inside the transaction. |
| tests/Laqeetha.Tests/Integration/ItemRowLockSession.cs | Added | Test helper: one DbContext with its own connection, session id and open transaction. Waits (for a condition, not a fixed time) until SQL Server reports a request blocked by a session. |
| tests/Laqeetha.Tests/Integration/ItemRowLockTests.cs | Added | Deterministic tests: the second transaction is blocked by the first (sys.dm_exec_requests), continues only after the commit and sees the committed status. Also: LOCK_TIMEOUT 0 conflict and release on rollback, different items do not wait, and calling outside a transaction throws. |

### How it was checked

- dotnet build passes with 0 warnings and 0 errors.
- dotnet test passes: 295 tests (integration tests on the docker compose SQL Server).
