using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Reads Notifications directly from the test database (to check what an operation created).
public static class TestNotifications
{
    // Every notification in the database, oldest first.
    public static async Task<List<Notification>> AllAsync(LaqeethaWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Notifications.OrderBy(n => n.NotificationId).ToListAsync();
    }
}
