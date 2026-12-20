using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(int notificationId);

    // Notifications of one user, newest first.
    Task<List<Notification>> GetByRecipientAsync(int recipientId);

    Task<int> CountUnreadAsync(int recipientId);

    void Add(Notification notification);
}
