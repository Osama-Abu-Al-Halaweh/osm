## LAQ-16: Repository layer and transaction boundary

Adds the repository interfaces and EF Core implementations, the unit of work with transactions, DI registration and the Repository pattern documentation.

### Files

| File | Change | What it does |
|---|---|---|
| `docs/patterns.md` | Added | Where the Repository pattern is and why it was chosen. |
| `src/Laqeetha.Web/DataAccess/Repositories/AuthorizedOfficerRepository.cs` | Added | EF Core implementation: get by id or by Employee Number. |
| `src/Laqeetha.Web/DataAccess/Repositories/ClaimRepository.cs` | Added | EF Core implementation: get by id, by item, by claimant, all (optional status), add. |
| `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Added | EF Core implementation: get by id, search with optional filters, has-claims check, add, remove. |
| `src/Laqeetha.Web/DataAccess/Repositories/HandoverRepository.cs` | Added | EF Core implementation: get by id or by claim, add. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IAuthorizedOfficerRepository.cs` | Added | Interface for authorized officer lookups. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IClaimRepository.cs` | Added | Interface for claim data access. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Added | Interface for found item data access and search. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IHandoverRepository.cs` | Added | Interface for handover data access. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/ILostReportRepository.cs` | Added | Interface for lost report data access. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/INotificationRepository.cs` | Added | Interface for notifications: by recipient newest first and unread count. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IUnitOfWork.cs` | Added | SaveChangesAsync and BeginTransactionAsync for atomic multi-table operations. |
| `src/Laqeetha.Web/DataAccess/Repositories/LostReportRepository.cs` | Added | EF Core implementation: get by id, by owner, all, add, remove. |
| `src/Laqeetha.Web/DataAccess/Repositories/NotificationRepository.cs` | Added | EF Core implementation: get by id, by recipient newest first, unread count, add. |
| `src/Laqeetha.Web/DataAccess/Repositories/UnitOfWork.cs` | Added | Wraps DbContext.SaveChangesAsync and Database.BeginTransactionAsync. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers the six repositories and the unit of work as scoped services. |
| `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
