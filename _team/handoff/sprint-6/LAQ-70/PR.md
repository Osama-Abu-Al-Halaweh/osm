Title: LAQ-70: Notifications page and unread counter

## LAQ-70: Notifications page and unread counter

Adds PG-09 /Notifications (Students only) with EP-23 and EP-25: notifications newest first with the unread count, Mark as read shows the
notification as read and the count goes down, and read notifications stay in the list. The counter in the navigation bar now works:
unread-counter.js (Students only) makes exactly ONE call to EP-24 per page load and uses no timers. The Notifications page updates the badge
itself, without a second EP-24 call.

### Files

| File | Change | What it does |
|---|---|---|
| `src/Laqeetha.Web/Controllers/NotificationsController.cs` | Added | Index() for /Notifications, StudentOnly. |
| `src/Laqeetha.Web/Views/Notifications/Index.cshtml` | Added | Page shell: unread summary, the list and the empty state. |
| `src/Laqeetha.Web/Views/Shared/_Layout.cshtml` | Modified | Includes unread-counter.js for Students only. |
| `src/Laqeetha.Web/wwwroot/css/site.css` | Modified | Styles for the notification list (unread / read). |
| `src/Laqeetha.Web/wwwroot/js/notifications.js` | Added | EP-23 list as text; Mark as read (EP-25); updates the badge with unreadCounter.set(). |
| `src/Laqeetha.Web/wwwroot/js/unread-counter.js` | Added | ONE EP-24 call per page load, no timers; set() for the Notifications page. |
| `tests/Laqeetha.Tests/Integration/NotificationsPageTests.cs` | Added | Page and roles; counter only for Students; one EP-24 call; no timers; no innerHTML. |
| `src/Laqeetha.Web/Views/Notifications/.gitkeep` | Deleted | Removed: the folder now has a real file. |

### How it was checked

- `dotnet build` passes with 0 warnings and 0 errors.
- `dotnet test` passes: 479 tests (integration tests on the docker compose SQL Server).
