# Sprint 6 — file owners

Every file added, changed or deleted in sprint 6, in ticket order.
A file changed by several tickets lists all of them in order: each owner copies it only in their own ticket's step.

| # | File | Change | Ticket(s) | Owner(s) |
|---|---|---|---|---|
| 1 | `src/Laqeetha.Web/Business/Factories/NotificationMessages.cs` | Modified | LAQ-64 | Omar |
| 2 | `src/Laqeetha.Web/Business/Services/ClaimService.cs` | Modified → Modified | LAQ-64 → LAQ-65 | Omar → Mostafa |
| 3 | `src/Laqeetha.Web/Business/Services/Interfaces/IClaimService.cs` | Modified → Modified | LAQ-64 → LAQ-65 | Omar → Mostafa |
| 4 | `src/Laqeetha.Web/Controllers/Api/ClaimsController.cs` | Modified → Modified | LAQ-64 → LAQ-65 | Omar → Mostafa |
| 5 | `src/Laqeetha.Web/DataAccess/Repositories/FoundItemRepository.cs` | Modified | LAQ-64 | Omar |
| 6 | `src/Laqeetha.Web/DataAccess/Repositories/Interfaces/IFoundItemRepository.cs` | Modified | LAQ-64 | Omar |
| 7 | `tests/Laqeetha.Tests/Integration/ApproveClaimTests.cs` | Added | LAQ-64 | Omar |
| 8 | `tests/Laqeetha.Tests/Integration/ItemRowLockSession.cs` | Modified | LAQ-64 | Omar |
| 9 | `tests/Laqeetha.Tests/Integration/ItemRowLockTests.cs` | Modified | LAQ-64 | Omar |
| 10 | `tests/Laqeetha.Tests/Integration/TestNotifications.cs` | Added → Modified | LAQ-64 → LAQ-66 | Omar → Mostafa |
| 11 | `tests/Laqeetha.Tests/Unit/ClaimServiceApproveTests.cs` | Added | LAQ-64 | Omar |
| 12 | `tests/Laqeetha.Tests/Unit/ClaimServiceMyClaimsTests.cs` | Modified | LAQ-64 | Omar |
| 13 | `tests/Laqeetha.Tests/Unit/ClaimServiceReviewTests.cs` | Modified | LAQ-64 | Omar |
| 14 | `tests/Laqeetha.Tests/Unit/ClaimServiceSubmitTests.cs` | Modified | LAQ-64 | Omar |
| 15 | `tests/Laqeetha.Tests/Integration/RejectClaimTests.cs` | Added | LAQ-65 | Mostafa |
| 16 | `tests/Laqeetha.Tests/Unit/ClaimServiceRejectTests.cs` | Added | LAQ-65 | Mostafa |
| 17 | `src/Laqeetha.Web/Business/DTOs/NotificationListResponse.cs` | Added | LAQ-66 | Mostafa |
| 18 | `src/Laqeetha.Web/Business/DTOs/NotificationResponse.cs` | Added | LAQ-66 | Mostafa |
| 19 | `src/Laqeetha.Web/Business/DTOs/UnreadCountResponse.cs` | Added | LAQ-66 | Mostafa |
| 20 | `src/Laqeetha.Web/Business/Services/Interfaces/INotificationService.cs` | Added | LAQ-66 | Mostafa |
| 21 | `src/Laqeetha.Web/Business/Services/NotificationService.cs` | Added | LAQ-66 | Mostafa |
| 22 | `src/Laqeetha.Web/Controllers/Api/NotificationsController.cs` | Added | LAQ-66 | Mostafa |
| 23 | `src/Laqeetha.Web/Program.cs` | Modified → Modified | LAQ-66 → LAQ-67 | Mostafa → Osama |
| 24 | `tests/Laqeetha.Tests/Integration/NotificationsApiTests.cs` | Added | LAQ-66 | Mostafa |
| 25 | `tests/Laqeetha.Tests/Unit/NotificationServiceTests.cs` | Added | LAQ-66 | Mostafa |
| 26 | `src/Laqeetha.Web/Business/DTOs/HandoverRequest.cs` | Added | LAQ-67 | Osama |
| 27 | `src/Laqeetha.Web/Business/DTOs/HandoverResponse.cs` | Added | LAQ-67 | Osama |
| 28 | `src/Laqeetha.Web/Business/Services/HandoverService.cs` | Added | LAQ-67 | Osama |
| 29 | `src/Laqeetha.Web/Business/Services/Interfaces/IHandoverService.cs` | Added | LAQ-67 | Osama |
| 30 | `src/Laqeetha.Web/Controllers/Api/ApiExceptionFilter.cs` | Modified | LAQ-67 | Osama |
| 31 | `src/Laqeetha.Web/Controllers/Api/HandoversController.cs` | Added | LAQ-67 | Osama |
| 32 | `tests/Laqeetha.Tests/Integration/RecordHandoverTests.cs` | Added | LAQ-67 | Osama |
| 33 | `tests/Laqeetha.Tests/Unit/ApiErrorMappingTests.cs` | Modified | LAQ-67 | Osama |
| 34 | `tests/Laqeetha.Tests/Unit/HandoverServiceTests.cs` | Added | LAQ-67 | Osama |
| 35 | `src/Laqeetha.Web/Views/Claims/ReviewDetails.cshtml` | Modified → Modified → Modified | LAQ-68 → LAQ-69 → LAQ-71 | Omar → Osama → Osama |
| 36 | `src/Laqeetha.Web/wwwroot/js/claim-review-details.js` | Modified → Modified → Modified | LAQ-68 → LAQ-69 → LAQ-71 | Omar → Osama → Osama |
| 37 | `tests/Laqeetha.Tests/Integration/ClaimsReviewPageTests.cs` | Modified → Modified → Modified | LAQ-68 → LAQ-69 → LAQ-71 | Omar → Osama → Osama |
| 38 | `src/Laqeetha.Web/Controllers/NotificationsController.cs` | Added | LAQ-70 | Mostafa |
| 39 | `src/Laqeetha.Web/Views/Notifications/.gitkeep` | Deleted | LAQ-70 | Mostafa |
| 40 | `src/Laqeetha.Web/Views/Notifications/Index.cshtml` | Added | LAQ-70 | Mostafa |
| 41 | `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | LAQ-70 | Mostafa |
| 42 | `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | LAQ-70 | Mostafa |
| 43 | `src/Laqeetha.Web/wwwroot/js/notifications.js` | Added | LAQ-70 | Mostafa |
| 44 | `src/Laqeetha.Web/wwwroot/js/unread-counter.js` | Added | LAQ-70 | Mostafa |
| 45 | `tests/Laqeetha.Tests/Integration/NotificationsPageTests.cs` | Added | LAQ-70 | Mostafa |
| 46 | `src/Laqeetha.Web/Controllers/HandoversController.cs` | Added | LAQ-71 | Osama |
| 47 | `src/Laqeetha.Web/Views/Handovers/.gitkeep` | Deleted | LAQ-71 | Osama |
| 48 | `src/Laqeetha.Web/Views/Handovers/Create.cshtml` | Added | LAQ-71 | Osama |
| 49 | `src/Laqeetha.Web/wwwroot/js/handover-create.js` | Added | LAQ-71 | Osama |
| 50 | `tests/Laqeetha.Tests/Integration/HandoverPageTests.cs` | Added | LAQ-71 | Osama |
