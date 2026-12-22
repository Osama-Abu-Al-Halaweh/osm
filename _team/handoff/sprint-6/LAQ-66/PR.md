Title: LAQ-66: Notifications list, unread count and mark as read API

## LAQ-66: Notifications list, unread count and mark as read API

Adds the notification endpoints for Students. EP-23 GET /api/notifications returns { items, unreadCount } with the caller's notifications
newest first. EP-24 GET /api/notifications/unread-count returns { unreadCount }. EP-25 POST /api/notifications/{id}/read marks a
notification as read and keeps it in the history. An Officer gets 403, another Student's notification 403, a missing one 404. The message is
the fixed text of the type (never stored).

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Business/DTOs/NotificationListResponse.cs` | Added | EP-23 response { items, unreadCount }. |
| `src/Laqeetha.Web/Business/DTOs/NotificationResponse.cs` | Added | Notification shape { id, claimId, type, message, isRead, createdAt }. |
| `src/Laqeetha.Web/Business/DTOs/UnreadCountResponse.cs` | Added | EP-24 response { unreadCount }. |
| `src/Laqeetha.Web/Business/Services/Interfaces/INotificationService.cs` | Added | Interface of the notification service. |
| `src/Laqeetha.Web/Business/Services/NotificationService.cs` | Added | Own list newest first + count; COUNT query; mark as read (404, then 403), never deletes. |
| `src/Laqeetha.Web/Controllers/Api/NotificationsController.cs` | Added | EP-23, EP-24, EP-25; StudentOnly on the whole controller. |
| `src/Laqeetha.Web/Program.cs` | Modified | Registers INotificationService -> NotificationService. |
| `tests/Laqeetha.Tests/Integration/NotificationsApiTests.cs` | Added | Seeded data: order, count, own only, mark read keeps it, 403 other/Officer, 404, 401, 400. |
| `tests/Laqeetha.Tests/Integration/TestNotifications.cs` | Modified | Adds CreateAsync to seed a notification for a claim. |
| `tests/Laqeetha.Tests/Unit/NotificationServiceTests.cs` | Added | Unit tests: list and count use the caller's id; mark as read rules. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 442 tests (integration tests on the docker compose SQL Server).
