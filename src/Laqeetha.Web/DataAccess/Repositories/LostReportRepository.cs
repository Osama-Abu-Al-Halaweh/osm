using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class LostReportRepository : ILostReportRepository
{
    private readonly LaqeethaDbContext _db;

    public LostReportRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<LostReport?> GetByIdAsync(int lostReportId)
    {
        return _db.LostReports
            .Include(r => r.Owner)
            .FirstOrDefaultAsync(r => r.LostReportId == lostReportId);
    }

    public Task<List<LostReport>> GetByOwnerAsync(int ownerId)
    {
        return _db.LostReports
            .Where(r => r.OwnerId == ownerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public Task<List<LostReport>> GetAllAsync()
    {
        return _db.LostReports
            .Include(r => r.Owner)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public void Add(LostReport lostReport)
    {
        _db.LostReports.Add(lostReport);
    }

    public void Remove(LostReport lostReport)
    {
        _db.LostReports.Remove(lostReport);
    }
}
