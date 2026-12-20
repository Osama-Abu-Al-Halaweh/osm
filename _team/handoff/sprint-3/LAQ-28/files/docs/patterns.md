# Design Patterns in Laqeetha

Laqeetha uses two design patterns: **Repository** and **Factory**. This document explains where each one is and why it was chosen.

## Repository pattern

### Where it is

| Part | Location |
|---|---|
| Interfaces (one per entity) | `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/` |
| EF Core implementations | `src/Laqeetha.Web/DataAccess/Repositories/` |
| Unit of work (save + transaction) | `IUnitOfWork` / `UnitOfWork` in the same folders |
| Registration (scoped, one per request) | `src/Laqeetha.Web/Program.cs` |

Repositories: `ILostReportRepository`, `IFoundItemRepository`, `IClaimRepository`, `IHandoverRepository`,
`INotificationRepository`, `IAuthorizedOfficerRepository`.

### How it is used

```
Controller  ->  Service (business rules)  ->  Repository interface  ->  EF Core DbContext  ->  SQL Server
```

- A repository only reads and writes data: get by id, add, remove (only where deleting is allowed), and simple queries
  such as the found item search with optional filters or the notifications of a user, newest first.
- A repository contains **no business rules**. For example, `IFoundItemRepository.HasClaimsAsync` only answers
  "does this item have claims?"; the rule "an item with claims cannot be deleted" is in the service.
- Repositories do not save. The service calls `IUnitOfWork.SaveChangesAsync()` once, so all changes of one operation
  are saved together. When an operation changes several tables (for example approving a claim, reserving the item
  and creating a notification), the service wraps it in `IUnitOfWork.BeginTransactionAsync()`.
- All queries use LINQ, so EF Core sends every value as a SQL parameter (no SQL built from strings).

### Why we chose it

1. **Separation of layers:** services work with interfaces and do not depend on EF Core details.
2. **Testability:** unit tests replace a repository with a mock (Moq) and test the business rules without a database.
3. **One place for queries:** each query is written once and reused by every service that needs it.
4. **Security:** data access goes through EF Core LINQ only, which prevents SQL injection.

## Factory pattern

### Where it is

| Part | Location |
|---|---|
| Interface | `src/Laqeetha.Web/Business/Factories/INotificationFactory.cs` |
| Implementation | `src/Laqeetha.Web/Business/Factories/NotificationFactory.cs` |
| Fixed notification texts | `src/Laqeetha.Web/Business/Factories/NotificationMessages.cs` |
| Registration (scoped) | `src/Laqeetha.Web/Program.cs` |

### How it is used

```
Claim operation (approve / reject / handover)  ->  INotificationFactory.Create(claim, type)  ->  Notification
                                               ->  INotificationRepository.Add(notification)
```

- `NotificationFactory` is the **only** place that creates `Notification` entities. Given a claim and an outcome
  (`ClaimApproved`, `ClaimRejected` or `ClaimClosed`) it fills every field the same way:
  `RecipientId` = the claimant, `ClaimId`, `Type`, `IsRead = false`, and `CreatedAt` in UTC from `TimeProvider`.
  An unknown type is refused.
- The notification text is **not stored** (API-D6). `NotificationMessages.For(type)` returns the fixed display text
  of each type, including the fixed rejection message, so the text is written in one place only.
- Services receive `INotificationFactory` through dependency injection; they never fill notification fields themselves.

### Why we chose it

1. **One place for creation rules:** the three claim outcomes (approve, reject, handover) all create notifications;
   the factory makes sure each one is built the same way, so a rule changes in one place.
2. **Simpler services:** the service that runs a claim operation decides *when* a notification is needed, the factory decides *how* it is built.
3. **Testability:** the factory is tested on its own with a test clock, and services can use a mocked `INotificationFactory`.
4. **Consistent texts:** because the text comes from the type, a notification always shows the current fixed message.
