using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Notification rules. The caller always comes from ICurrentUser (the cookie). Students only (checked by the controller).
public interface INotificationService
{
    // FR-21: the caller's notifications, newest first, with the number of unread ones.
    Task<NotificationListResponse> GetMyNotificationsAsync();

    // FR-21: only the number of unread notifications of the caller.
    Task<UnreadCountResponse> GetUnreadCountAsync();

    // FR-21: marks one of the caller's notifications as read (it stays in the history).
    // Missing -> 404; another Student's notification -> 403.
    Task<NotificationResponse> MarkAsReadAsync(int notificationId);
}
