using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// Creates and reads Claims directly in the test database (for tests that need existing claims).
public static class TestClaims
{
    // Approved and Rejected claims need a reviewer and a review time (CK_Claim_Review), so pass reviewerId for them.
    public static async Task<Claim> CreateAsync(
        LaqeethaWebApplicationFactory factory,
        int foundItemId,
        int claimantId,
        string status = ClaimStatus.Pending,
        int? reviewerId = null,
        string proofDetails = "It has my initials inside.",
        DateTime? createdAt = null)
    {
        var isReviewed = status == ClaimStatus.Approved || status == ClaimStatus.Rejected;
        if (isReviewed && reviewerId == null)
        {
            throw new ArgumentException("Approved and Rejected claims need a reviewer.", nameof(reviewerId));
        }

        var claim = new Claim
        {
            FoundItemId = foundItemId,
            ClaimantId = claimantId,
            ProofDetails = proofDetails,
            Status = status,
            CreatedAt = createdAt ?? DateTime.UtcNow,
            ReviewedById = isReviewed ? reviewerId : null,
            ReviewedAt = isReviewed ? DateTime.UtcNow : null
        };

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        db.Claims.Add(claim);
        await db.SaveChangesAsync();
        return claim;
    }

    // Every claim in the database, oldest first.
    public static async Task<List<Claim>> AllAsync(LaqeethaWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Claims.OrderBy(c => c.ClaimId).ToListAsync();
    }
}
