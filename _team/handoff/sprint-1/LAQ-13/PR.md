## LAQ-13: Domain entities and extended Identity user

Adds the seven domain entities, the int-keyed Identity user and role, and the allowed status/type values as constants.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Domain/Entities/AppRole.cs` | Added | Identity role with an int key (Student, SecurityOfficer). |
| `src/Laqeetha.Web/Domain/Entities/AuthorizedOfficer.cs` | Added | Employee Numbers that are allowed to register as Security Officers. |
| `src/Laqeetha.Web/Domain/Entities/Claim.cs` | Added | A student's ownership claim on a found item, with review fields. |
| `src/Laqeetha.Web/Domain/Entities/ClaimStatus.cs` | Added | Allowed Claim status values: Pending, Approved, Rejected, Closed. |
| `src/Laqeetha.Web/Domain/Entities/FoundItem.cs` | Added | An item held by Security after it was found. |
| `src/Laqeetha.Web/Domain/Entities/FoundItemStatus.cs` | Added | Allowed FoundItem status values: Available, Reserved, Returned. |
| `src/Laqeetha.Web/Domain/Entities/Handover.cs` | Added | Record of handing an approved claim's item to the student. |
| `src/Laqeetha.Web/Domain/Entities/LostReport.cs` | Added | An item a student reports as lost. |
| `src/Laqeetha.Web/Domain/Entities/LostReportStatus.cs` | Added | Allowed LostReport status values: Open, Resolved. |
| `src/Laqeetha.Web/Domain/Entities/Notification.cs` | Added | In-app notification to the claimant about their claim. |
| `src/Laqeetha.Web/Domain/Entities/NotificationType.cs` | Added | Allowed notification types: ClaimApproved, ClaimRejected, ClaimClosed. |
| `src/Laqeetha.Web/Domain/Entities/User.cs` | Added | Application user extending IdentityUser<int> with first/last name and StudentId or EmployeeNumber. |
| `src/Laqeetha.Web/Domain/Entities/.gitkeep` | Deleted | Placeholder removed: the folder now contains real files. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
