# Sprint 4 — file owners

Every file added, changed or deleted in sprint 4, in ticket order.
A file changed by several tickets lists all of them in order: each owner copies it only in their own ticket's step.

| # | File | Change | Ticket(s) | Owner(s) |
|---|---|---|---|---|
| 1 | `src/Laqeetha.Web/Business/DTOs/FoundItemRequest.cs` | Added | LAQ-42 | Osama |
| 2 | `src/Laqeetha.Web/Business/DTOs/FoundItemResponse.cs` | Added | LAQ-42 | Osama |
| 3 | `src/Laqeetha.Web/Business/Services/FoundItemService.cs` | Added → Modified → Modified → Modified | LAQ-42 → LAQ-45 → LAQ-43 → LAQ-44 | Osama → Osama → Omar → Omar |
| 4 | `src/Laqeetha.Web/Business/Services/Interfaces/IFoundItemService.cs` | Added → Modified → Modified → Modified | LAQ-42 → LAQ-45 → LAQ-43 → LAQ-44 | Osama → Osama → Omar → Omar |
| 5 | `src/Laqeetha.Web/Controllers/Api/FoundItemsController.cs` | Added → Modified → Modified → Modified | LAQ-42 → LAQ-45 → LAQ-43 → LAQ-44 | Osama → Osama → Omar → Omar |
| 6 | `src/Laqeetha.Web/Program.cs` | Modified | LAQ-42 | Osama |
| 7 | `tests/Laqeetha.Tests/Integration/RegisterFoundItemTests.cs` | Added | LAQ-42 | Osama |
| 8 | `tests/Laqeetha.Tests/Integration/TestFoundItems.cs` | Added | LAQ-42 | Osama |
| 9 | `tests/Laqeetha.Tests/Unit/FoundItemServiceCreateTests.cs` | Added | LAQ-42 | Osama |
| 10 | `src/Laqeetha.Web/Business/DTOs/FoundItemSearchRequest.cs` | Added | LAQ-45 | Osama |
| 11 | `tests/Laqeetha.Tests/Integration/BrowseFoundItemsTests.cs` | Added | LAQ-45 | Osama |
| 12 | `tests/Laqeetha.Tests/Unit/FoundItemServiceSearchTests.cs` | Added | LAQ-45 | Osama |
| 13 | `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Modified | LAQ-43 | Omar |
| 14 | `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Modified | LAQ-43 | Omar |
| 15 | `tests/Laqeetha.Tests/Integration/EditFoundItemTests.cs` | Added | LAQ-43 | Omar |
| 16 | `tests/Laqeetha.Tests/Unit/FoundItemServiceEditTests.cs` | Added | LAQ-43 | Omar |
| 17 | `tests/Laqeetha.Tests/Integration/DeleteFoundItemTests.cs` | Added | LAQ-44 | Omar |
| 18 | `tests/Laqeetha.Tests/Unit/FoundItemServiceDeleteTests.cs` | Added | LAQ-44 | Omar |
| 19 | `src/Laqeetha.Web/Controllers/LostReportsController.cs` | Added → Modified → Modified → Modified | LAQ-46 → LAQ-47 → LAQ-48 → LAQ-51 | Mostafa → Mostafa → Mostafa → Mostafa |
| 20 | `src/Laqeetha.Web/Views/LostReports/.gitkeep` | Deleted | LAQ-46 | Mostafa |
| 21 | `src/Laqeetha.Web/Views/LostReports/Create.cshtml` | Added | LAQ-46 | Mostafa |
| 22 | `src/Laqeetha.Web/Views/LostReports/_LostReportForm.cshtml` | Added | LAQ-46 | Mostafa |
| 23 | `src/Laqeetha.Web/wwwroot/js/lost-report-form.js` | Added → Modified | LAQ-46 → LAQ-48 | Mostafa → Mostafa |
| 24 | `tests/Laqeetha.Tests/Integration/LostReportPagesTests.cs` | Added → Modified → Modified → Modified → Modified → Modified | LAQ-46 → LAQ-47 → LAQ-48 → LAQ-49 → LAQ-50 → LAQ-51 | Mostafa → Mostafa → Mostafa → Mostafa → Mostafa → Mostafa |
| 25 | `src/Laqeetha.Web/Views/LostReports/My.cshtml` | Added → Modified | LAQ-47 → LAQ-48 | Mostafa → Mostafa |
| 26 | `src/Laqeetha.Web/wwwroot/css/site.css` | Modified → Modified → Modified → Modified → Modified → Modified → Modified | LAQ-47 → LAQ-48 → LAQ-49 → LAQ-50 → LAQ-51 → LAQ-52 → LAQ-54 | Mostafa → Mostafa → Mostafa → Mostafa → Mostafa → Osama → Omar |
| 27 | `src/Laqeetha.Web/wwwroot/js/my-lost-reports.js` | Added → Modified → Modified → Modified | LAQ-47 → LAQ-48 → LAQ-49 → LAQ-50 | Mostafa → Mostafa → Mostafa → Mostafa |
| 28 | `src/Laqeetha.Web/Views/LostReports/Edit.cshtml` | Added | LAQ-48 | Mostafa |
| 29 | `src/Laqeetha.Web/Views/LostReports/All.cshtml` | Added | LAQ-51 | Mostafa |
| 30 | `src/Laqeetha.Web/wwwroot/js/officer-lost-reports.js` | Added | LAQ-51 | Mostafa |
| 31 | `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Modified → Modified → Modified | LAQ-52 → LAQ-54 → LAQ-53 | Osama → Omar → Omar |
| 32 | `src/Laqeetha.Web/Views/FoundItems/Create.cshtml` | Added | LAQ-52 | Osama |
| 33 | `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Modified → Modified | LAQ-52 → LAQ-54 | Osama → Omar |
| 34 | `src/Laqeetha.Web/Views/FoundItems/_FoundItemForm.cshtml` | Added | LAQ-52 | Osama |
| 35 | `src/Laqeetha.Web/wwwroot/js/found-item-form.js` | Added → Modified | LAQ-52 → LAQ-53 | Osama → Omar |
| 36 | `tests/Laqeetha.Tests/Integration/FoundItemFormPageTests.cs` | Added → Modified | LAQ-52 → LAQ-53 | Osama → Omar |
| 37 | `src/Laqeetha.Web/wwwroot/js/found-items-manage.js` | Added | LAQ-54 | Omar |
| 38 | `tests/Laqeetha.Tests/Integration/FoundItemsManagePageTests.cs` | Added | LAQ-54 | Omar |
| 39 | `src/Laqeetha.Web/Views/FoundItems/Edit.cshtml` | Added | LAQ-53 | Omar |
