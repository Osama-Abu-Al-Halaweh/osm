# Sprint 3 — file owners

Every file added, changed or deleted in sprint 3, in ticket order.
A file changed by several tickets lists all of them in order: each owner copies it only in their own ticket's step.

| # | File | Change | Ticket(s) | Owner(s) |
|---|---|---|---|---|
| 1 | `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified → Modified | LAQ-29 → LAQ-40 | Osama → Omar |
| 2 | `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | LAQ-29 | Osama |
| 3 | `src/Laqeetha.Web/wwwroot/js/api.js` | Added | LAQ-29 | Osama |
| 4 | `tests/Laqeetha.Tests/Integration/LayoutNavigationTests.cs` | Added | LAQ-29 | Osama |
| 5 | `src/Laqeetha.Web/wwwroot/js/.gitkeep` | Deleted | LAQ-29 | Osama |
| 6 | `src/Laqeetha.Web/Controllers/AccountController.cs` | Added → Modified | LAQ-37 → LAQ-39 | Osama → Omar |
| 7 | `src/Laqeetha.Web/Views/Account/Register.cshtml` | Added → Modified | LAQ-37 → LAQ-38 | Osama → Osama |
| 8 | `src/Laqeetha.Web/wwwroot/js/register.js` | Added → Modified | LAQ-37 → LAQ-38 | Osama → Osama |
| 9 | `tests/Laqeetha.Tests/Integration/RegisterPageTests.cs` | Added → Modified | LAQ-37 → LAQ-38 | Osama → Osama |
| 10 | `src/Laqeetha.Web/Views/Account/.gitkeep` | Deleted | LAQ-37 | Osama |
| 11 | `src/Laqeetha.Web/Controllers/FoundItemsController.cs` | Added | LAQ-39 | Omar |
| 12 | `src/Laqeetha.Web/Views/Account/Login.cshtml` | Added | LAQ-39 | Omar |
| 13 | `src/Laqeetha.Web/Views/FoundItems/Index.cshtml` | Added | LAQ-39 | Omar |
| 14 | `src/Laqeetha.Web/Views/FoundItems/Manage.cshtml` | Added | LAQ-39 | Omar |
| 15 | `src/Laqeetha.Web/wwwroot/js/login.js` | Added | LAQ-39 | Omar |
| 16 | `tests/Laqeetha.Tests/Integration/LoginPageTests.cs` | Added | LAQ-39 | Omar |
| 17 | `src/Laqeetha.Web/Views/FoundItems/.gitkeep` | Deleted | LAQ-39 | Omar |
| 18 | `src/Laqeetha.Web/wwwroot/js/logout.js` | Added | LAQ-40 | Omar |
| 19 | `tests/Laqeetha.Tests/Integration/LogoutTests.cs` | Modified → Modified | LAQ-40 → LAQ-41 | Omar → Omar |
| 20 | `src/Laqeetha.Web/Business/DTOs/LostReportRequest.cs` | Added | LAQ-31 | Omar |
| 21 | `src/Laqeetha.Web/Business/DTOs/LostReportResponse.cs` | Added → Modified | LAQ-31 → LAQ-33 | Omar → Mostafa |
| 22 | `src/Laqeetha.Web/Business/Services/CampusDate.cs` | Added | LAQ-31 | Omar |
| 23 | `src/Laqeetha.Web/Business/Services/Interfaces/ILostReportService.cs` | Added → Modified → Modified → Modified → Modified → Modified | LAQ-31 → LAQ-32 → LAQ-33 → LAQ-34 → LAQ-35 → LAQ-36 | Omar → Omar → Mostafa → Mostafa → Mostafa → Mostafa |
| 24 | `src/Laqeetha.Web/Business/Services/LostReportService.cs` | Added → Modified → Modified → Modified → Modified → Modified | LAQ-31 → LAQ-32 → LAQ-33 → LAQ-34 → LAQ-35 → LAQ-36 | Omar → Omar → Mostafa → Mostafa → Mostafa → Mostafa |
| 25 | `src/Laqeetha.Web/Controllers/Api/ApiAuthorizationResultHandler.cs` | Added | LAQ-31 | Omar |
| 26 | `src/Laqeetha.Web/Controllers/Api/LostReportsController.cs` | Added → Modified → Modified → Modified → Modified → Modified | LAQ-31 → LAQ-32 → LAQ-33 → LAQ-34 → LAQ-35 → LAQ-36 | Omar → Omar → Mostafa → Mostafa → Mostafa → Mostafa |
| 27 | `src/Laqeetha.Web/Program.cs` | Modified → Modified | LAQ-31 → LAQ-28 | Omar → Omar |
| 28 | `tests/Laqeetha.Tests/Integration/CreateLostReportTests.cs` | Added | LAQ-31 | Omar |
| 29 | `tests/Laqeetha.Tests/Unit/CampusDateTests.cs` | Added | LAQ-31 | Omar |
| 30 | `tests/Laqeetha.Tests/Unit/LostReportServiceCreateTests.cs` | Added | LAQ-31 | Omar |
| 31 | `src/Laqeetha.Web/Business/DTOs/ListResponse.cs` | Added | LAQ-32 | Omar |
| 32 | `tests/Laqeetha.Tests/Integration/MyLostReportsTests.cs` | Added | LAQ-32 | Omar |
| 33 | `tests/Laqeetha.Tests/Integration/TestLostReports.cs` | Added | LAQ-32 | Omar |
| 34 | `tests/Laqeetha.Tests/Unit/LostReportServiceMyReportsTests.cs` | Added | LAQ-32 | Omar |
| 35 | `src/Laqeetha.Web/Business/DTOs/LostReportOwnerResponse.cs` | Added | LAQ-33 | Mostafa |
| 36 | `tests/Laqeetha.Tests/Integration/AntiforgeryHelper.cs` | Modified | LAQ-33 | Mostafa |
| 37 | `tests/Laqeetha.Tests/Integration/EditLostReportTests.cs` | Added | LAQ-33 | Mostafa |
| 38 | `tests/Laqeetha.Tests/Unit/LostReportServiceEditTests.cs` | Added | LAQ-33 | Mostafa |
| 39 | `tests/Laqeetha.Tests/Integration/DeleteLostReportTests.cs` | Added | LAQ-34 | Mostafa |
| 40 | `tests/Laqeetha.Tests/Unit/LostReportServiceDeleteTests.cs` | Added | LAQ-34 | Mostafa |
| 41 | `tests/Laqeetha.Tests/Integration/ResolveLostReportTests.cs` | Added | LAQ-35 | Mostafa |
| 42 | `tests/Laqeetha.Tests/Unit/LostReportServiceResolveTests.cs` | Added | LAQ-35 | Mostafa |
| 43 | `tests/Laqeetha.Tests/Integration/OfficerLostReportsTests.cs` | Added | LAQ-36 | Mostafa |
| 44 | `tests/Laqeetha.Tests/Unit/LostReportServiceAllReportsTests.cs` | Added | LAQ-36 | Mostafa |
| 45 | `tests/Laqeetha.Tests/Integration/AccessAcceptanceTests.cs` | Added | LAQ-41 | Omar |
| 46 | `tests/Laqeetha.Tests/Integration/AccessControlTests.cs` | Modified | LAQ-41 | Omar |
| 47 | `tests/Laqeetha.Tests/Integration/CookieAuthenticationTests.cs` | Modified | LAQ-41 | Omar |
| 48 | `tests/Laqeetha.Tests/Integration/LaqeethaWebApplicationFactory.cs` | Modified | LAQ-41 | Omar |
| 49 | `tests/Laqeetha.Tests/Integration/LoginTests.cs` | Modified | LAQ-41 | Omar |
| 50 | `tests/Laqeetha.Tests/Integration/RegisterStudentTests.cs` | Modified | LAQ-41 | Omar |
| 51 | `tests/Laqeetha.Tests/Integration/TestEndpointsController.cs` | Deleted | LAQ-41 | Omar |
| 52 | `docs/patterns.md` | Modified | LAQ-28 | Omar |
| 53 | `src/Laqeetha.Web/Business/Factories/INotificationFactory.cs` | Added | LAQ-28 | Omar |
| 54 | `src/Laqeetha.Web/Business/Factories/NotificationFactory.cs` | Added | LAQ-28 | Omar |
| 55 | `src/Laqeetha.Web/Business/Factories/NotificationMessages.cs` | Added | LAQ-28 | Omar |
| 56 | `tests/Laqeetha.Tests/Unit/NotificationFactoryTests.cs` | Added | LAQ-28 | Omar |
| 57 | `src/Laqeetha.Web/Business/Factories/.gitkeep` | Deleted | LAQ-28 | Omar |
