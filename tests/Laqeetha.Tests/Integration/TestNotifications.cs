using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Creates and reads Notifications directly in the test database
// (seeded notifications for the notification tests, and checks of what an operation created).
public static class TestNotifications
{
    // A notification for the claimant of the claim (one notification per claim: UX_Notification_ClaimId).
    public static async Task<Notification> CreateAsync(
        LaqeethaWebApplicationFactory factory,
        Claim claim,
        string type,
        bool isRead = false,
        DateTime? createdAt = null)
    {
        var notification = new Notification
        {
            RecipientId = claim.ClaimantId,
            ClaimId = claim.ClaimId,
            Type = type,
            IsRead = isRead,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
        return notification;
    }

    // Every notification in the database, oldest first.
    public static async Task<List<Notification>> AllAsync(LaqeethaWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Notifications.OrderBy(n => n.NotificationId).ToListAsync();
    }
}
