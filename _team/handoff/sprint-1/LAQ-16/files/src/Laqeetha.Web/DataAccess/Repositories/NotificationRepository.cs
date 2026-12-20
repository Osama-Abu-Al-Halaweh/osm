using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly LaqeethaDbContext _db;

    public NotificationRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<Notification?> GetByIdAsync(int notificationId)
    {
        return _db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == notificationId);
    }

    public Task<List<Notification>> GetByRecipientAsync(int recipientId)
    {
        return _db.Notifications
            .Where(n => n.RecipientId == recipientId)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.NotificationId)
            .ToListAsync();
    }

    public Task<int> CountUnreadAsync(int recipientId)
    {
        return _db.Notifications.CountAsync(n => n.RecipientId == recipientId && !n.IsRead);
    }

    public void Add(Notification notification)
    {
        _db.Notifications.Add(notification);
    }
}
