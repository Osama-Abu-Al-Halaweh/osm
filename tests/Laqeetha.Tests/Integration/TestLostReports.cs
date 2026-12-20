using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Creates Lost Reports directly in the test database (for tests that need existing reports).
public static class TestLostReports
{
    public static async Task<LostReport> CreateAsync(
        LaqeethaWebApplicationFactory factory,
        int ownerId,
        string itemName = "Black Wallet",
        string status = LostReportStatus.Open,
        DateTime? createdAt = null)
    {
        var report = new LostReport
        {
            OwnerId = ownerId,
            ItemName = itemName,
            Description = $"{itemName} lost on campus.",
            Location = "Library",
            DateLost = new DateOnly(2026, 12, 1),
            Status = status,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        db.LostReports.Add(report);
        await db.SaveChangesAsync();
        return report;
    }

    // Reads a report again from the database (null if it was deleted).
    public static async Task<LostReport?> FindAsync(LaqeethaWebApplicationFactory factory, int lostReportId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.LostReports.FindAsync(lostReportId);
    }
}
