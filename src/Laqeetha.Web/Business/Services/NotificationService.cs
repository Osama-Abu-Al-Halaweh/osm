using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// All notification rules (FR-21). The controller only passes the request and returns the result.
// Notifications are CREATED by NotificationFactory in ClaimService (approve / reject); this service only reads them
// and marks them as read.
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notifications;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public NotificationService(INotificationRepository notifications, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    {
        _notifications = notifications;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    // EP-23: only the caller's notifications, newest first (the repository orders them), and the unread count.
    public async Task<NotificationListResponse> GetMyNotificationsAsync()
    {
        var notifications = await _notifications.GetByRecipientAsync(_currentUser.UserId);
        return new NotificationListResponse
        {
            Items = notifications.Select(ToResponse).ToList(),
            UnreadCount = notifications.Count(n => !n.IsRead)
        };
    }

    // EP-24: a COUNT query in the database (the list itself is not loaded).
    public async Task<UnreadCountResponse> GetUnreadCountAsync()
    {
        return new UnreadCountResponse { UnreadCount = await _notifications.CountUnreadAsync(_currentUser.UserId) };
    }

    // EP-25. Check order (API-D2): 404 missing -> 403 another Student's notification.
    // Marking as read only sets IsRead = true: the notification is never deleted (it stays in the history).
    // Marking an already read notification again is allowed and changes nothing.
    public async Task<NotificationResponse> MarkAsReadAsync(int notificationId)
    {
        var notification = await _notifications.GetByIdAsync(notificationId);
        if (notification == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The notification was not found.");
        }

        if (notification.RecipientId != _currentUser.UserId)
        {
            throw new BusinessRuleException(ErrorCodes.Forbidden, "You do not have permission to do this.");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await _unitOfWork.SaveChangesAsync();
        }

        return ToResponse(notification);
    }

    private static NotificationResponse ToResponse(Notification notification)
    {
        return new NotificationResponse
        {
            Id = notification.NotificationId,
            ClaimId = notification.ClaimId,
            Type = notification.Type,
            Message = NotificationMessages.For(notification.Type),   // fixed text, never stored (API-D6)
            IsRead = notification.IsRead,
            // SQL Server does not store the kind of a DateTime; the value is UTC, so mark it as UTC ("...Z").
            CreatedAt = DateTime.SpecifyKind(notification.CreatedAt, DateTimeKind.Utc)
        };
    }
}
