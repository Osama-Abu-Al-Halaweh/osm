## LAQ-14: DbContext and EF Core configurations

Adds the EF Core DbContext (with Identity) and one configuration class per entity with all lengths, defaults, CHECK constraints, indexes and foreign keys (no cascade deletes).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/DataAccess/Configurations/AuthorizedOfficerConfiguration.cs` | Added | Key, EmployeeNumber length, IsRegistered default, and EmployeeNumber as a unique alternate key. |
| `src/Laqeetha.Web/DataAccess/Configurations/ClaimConfiguration.cs` | Added | Claim columns, CHECKs (status, proof not blank, review rule), filtered unique indexes, alternate key and foreign keys. |
| `src/Laqeetha.Web/DataAccess/Configurations/FoundItemConfiguration.cs` | Added | FoundItem columns, default status, CHECKs and the status/date index. |
| `src/Laqeetha.Web/DataAccess/Configurations/HandoverConfiguration.cs` | Added | Handover default time, one handover per claim, foreign keys. |
| `src/Laqeetha.Web/DataAccess/Configurations/LostReportConfiguration.cs` | Added | LostReport columns, default status, CHECKs, owner index and foreign key. |
| `src/Laqeetha.Web/DataAccess/Configurations/NotificationConfiguration.cs` | Added | Notification type CHECK, one notification per claim, recipient index (newest first, includes IsRead) and FK_Notification_ClaimOwner. |
| `src/Laqeetha.Web/DataAccess/Configurations/UserConfiguration.cs` | Added | User name lengths, StudentId-or-EmployeeNumber CHECK, filtered unique indexes and the link to AuthorizedOfficer. |
| `src/Laqeetha.Web/DataAccess/Context/LaqeethaDbContext.cs` | Added | EF Core context (Identity + six tables); applies all configurations and turns every foreign key to NO ACTION. |
| `src/Laqeetha.Web/Domain/Entities/Claim.cs` | Modified | Removes the Claim.Notification navigation (the notification is linked by the composite foreign key instead). |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers LaqeethaDbContext with SQL Server (DefaultConnection) and Identity (int users and roles, unique email). |
| `src/Laqeetha.Web/DataAccess/Configurations/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |
| `src/Laqeetha.Web/DataAccess/Context/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
