using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Seed;

// Sample data for local development only (called from Program.cs in the Development environment).
// It adds found items in each status. It creates no users, so no password is stored in source code.
public static class DevelopmentSeeder
{
    public static async Task SeedAsync(LaqeethaDbContext db)
    {
        // Run only once: if found items already exist, do nothing (no duplicates on the next start).
        if (await db.FoundItems.AnyAsync())
        {
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        db.FoundItems.AddRange(
            new FoundItem
            {
                ItemName = "Black Backpack",
                Description = "Black backpack with a laptop sleeve and a blue keychain.",
                Location = "Library, second floor",
                DateFound = today.AddDays(-2),
                Status = FoundItemStatus.Available
            },
            new FoundItem
            {
                ItemName = "Student Card",
                Description = "PPU student card found near the main gate.",
                Location = "Main gate",
                DateFound = today.AddDays(-1),
                Status = FoundItemStatus.Available
            },
            new FoundItem
            {
                ItemName = "Silver Watch",
                Description = "Silver wrist watch with a leather strap.",
                Location = "Engineering building, room B201",
                DateFound = today.AddDays(-6),
                Status = FoundItemStatus.Reserved
            },
            new FoundItem
            {
                ItemName = "Water Bottle",
                Description = "Green metal water bottle with stickers.",
                Location = "Cafeteria",
                DateFound = today.AddDays(-5),
                Status = FoundItemStatus.Reserved
            },
            new FoundItem
            {
                ItemName = "Calculator",
                Description = "Casio scientific calculator in a black case.",
                Location = "Exam hall 3",
                DateFound = today.AddDays(-12),
                Status = FoundItemStatus.Returned
            },
            new FoundItem
            {
                ItemName = "Umbrella",
                Description = "Red folding umbrella.",
                Location = "Administration building entrance",
                DateFound = today.AddDays(-10),
                Status = FoundItemStatus.Returned
            });

        await db.SaveChangesAsync();
    }
}
