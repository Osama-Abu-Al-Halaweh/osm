using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly LaqeethaDbContext _db;

    public ClaimRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<Claim?> GetByIdAsync(int claimId)
    {
        return _db.Claims
            .Include(c => c.FoundItem)
            .Include(c => c.Claimant)
            .FirstOrDefaultAsync(c => c.ClaimId == claimId);
    }

    public Task<List<Claim>> GetByFoundItemAsync(int foundItemId)
    {
        return _db.Claims
            .Where(c => c.FoundItemId == foundItemId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public Task<List<Claim>> GetByClaimantAsync(int claimantId)
    {
        return _db.Claims
            .Include(c => c.FoundItem)
            .Where(c => c.ClaimantId == claimantId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public Task<List<Claim>> GetAllAsync(string? status)
    {
        IQueryable<Claim> query = _db.Claims
            .Include(c => c.FoundItem)
            .Include(c => c.Claimant);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        return query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public Task<bool> HasPendingClaimAsync(int foundItemId, int claimantId)
    {
        return _db.Claims.AnyAsync(c =>
            c.FoundItemId == foundItemId && c.ClaimantId == claimantId && c.Status == ClaimStatus.Pending);
    }

    public void Add(Claim claim)
    {
        _db.Claims.Add(claim);
    }
}
