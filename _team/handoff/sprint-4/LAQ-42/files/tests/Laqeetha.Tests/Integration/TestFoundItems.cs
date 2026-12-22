using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Creates Found Items directly in the test database (for tests that need existing items).
public static class TestFoundItems
{
    public static async Task<FoundItem> CreateAsync(
        LaqeethaWebApplicationFactory factory,
        string itemName = "Black Backpack",
        string status = FoundItemStatus.Available,
        string location = "Library",
        DateOnly? dateFound = null,
        string? description = null)
    {
        var item = new FoundItem
        {
            ItemName = itemName,
            Description = description ?? $"{itemName} found on campus.",
            Location = location,
            DateFound = dateFound ?? new DateOnly(2026, 12, 1),
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        db.FoundItems.Add(item);
        await db.SaveChangesAsync();
        return item;
    }

    // Reads an item again from the database (null if it was deleted).
    public static async Task<FoundItem?> FindAsync(LaqeethaWebApplicationFactory factory, int foundItemId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.FoundItems.FindAsync(foundItemId);
    }

    // How many found items are in the database.
    public static async Task<int> CountAsync(LaqeethaWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.FoundItems.CountAsync();
    }
}
