using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class HandoverRepository : IHandoverRepository
{
    private readonly LaqeethaDbContext _db;

    public HandoverRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<Handover?> GetByIdAsync(int handoverId)
    {
        return _db.Handovers.FirstOrDefaultAsync(h => h.HandoverId == handoverId);
    }

    public Task<Handover?> GetByClaimIdAsync(int claimId)
    {
        return _db.Handovers.FirstOrDefaultAsync(h => h.ClaimId == claimId);
    }

    public void Add(Handover handover)
    {
        _db.Handovers.Add(handover);
    }
}
