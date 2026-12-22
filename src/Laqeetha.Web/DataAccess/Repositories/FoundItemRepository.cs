using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Web.DataAccess.Repositories;

public class FoundItemRepository : IFoundItemRepository
{
    private readonly LaqeethaDbContext _db;

    public FoundItemRepository(LaqeethaDbContext db)
    {
        _db = db;
    }

    public Task<FoundItem?> GetByIdAsync(int foundItemId)
    {
        return _db.FoundItems.FirstOrDefaultAsync(f => f.FoundItemId == foundItemId);
    }

    public Task<FoundItem?> LockByIdAsync(int foundItemId)
    {
        // Without a transaction SQL Server would release the lock as soon as the SELECT ends.
        if (_db.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException("LockByIdAsync must be called inside a transaction.");
        }

        // UPDLOCK: an update lock; two transactions cannot hold it on the same row at the same time.
        // ROWLOCK: lock only this row, not the page or the table.
        // HOLDLOCK: keep the lock until the transaction ends (commit or rollback).
        // FromSql turns {foundItemId} into a SQL parameter (@p0): the SQL is never built from strings.
        return _db.FoundItems
            .FromSql($"SELECT * FROM FoundItems WITH (UPDLOCK, ROWLOCK, HOLDLOCK) WHERE FoundItemId = {foundItemId}")
            .FirstOrDefaultAsync();
    }

    public Task<FoundItem?> LockByClaimIdAsync(int claimId)
    {
        if (_db.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException("LockByClaimIdAsync must be called inside a transaction.");
        }

        // ONE statement finds the claim's item AND takes the same item-row lock as LockByIdAsync.
        // FoundItems: UPDLOCK, ROWLOCK, HOLDLOCK (see LockByIdAsync).
        // Claims: READUNCOMMITTED = read the claim's FoundItemId without locking the claim row.
        // So nothing is locked before the item row, and the order stays "item row first, then claim rows".
        // (If the claim row were locked here, two approvals on the same item could deadlock:
        // each one would hold its own claim row while the other wants to close it.)
        // This is safe because a claim's FoundItemId never changes; the claim itself is read again AFTER this lock.
        // {claimId} becomes a SQL parameter (@p0).
        return _db.FoundItems
            .FromSql($"""
                SELECT f.* FROM FoundItems AS f WITH (UPDLOCK, ROWLOCK, HOLDLOCK)
                INNER JOIN Claims AS c WITH (READUNCOMMITTED) ON c.FoundItemId = f.FoundItemId
                WHERE c.ClaimId = {claimId}
                """)
            .FirstOrDefaultAsync();
    }

    public Task<List<FoundItem>> SearchAsync(
        string? status,
        string? keyword,
        string? location,
        DateOnly? dateFrom,
        DateOnly? dateTo)
    {
        // Start with all items and add only the filters that were given.
        // EF Core turns every value into a SQL parameter.
        IQueryable<FoundItem> query = _db.FoundItems;

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(f => f.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(f => f.ItemName.Contains(keyword) || f.Description.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(f => f.Location.Contains(location));
        }

        if (dateFrom != null)
        {
            query = query.Where(f => f.DateFound >= dateFrom);
        }

        if (dateTo != null)
        {
            query = query.Where(f => f.DateFound <= dateTo);
        }

        return query
            .OrderByDescending(f => f.DateFound)
            .ThenByDescending(f => f.FoundItemId)
            .ToListAsync();
    }

    public Task<bool> HasClaimsAsync(int foundItemId)
    {
        return _db.Claims.AnyAsync(c => c.FoundItemId == foundItemId);
    }

    public async Task<bool> UpdateIfAvailableAsync(
        int foundItemId,
        string itemName,
        string description,
        string location,
        DateOnly dateFound)
    {
        // UPDATE ... WHERE FoundItemId = @id AND Status = 'Available' (all values are SQL parameters).
        // If the status changed in the meantime (for example a claim was approved), no row is updated.
        var changedRows = await _db.FoundItems
            .Where(f => f.FoundItemId == foundItemId && f.Status == FoundItemStatus.Available)
            .ExecuteUpdateAsync(s => s
                .SetProperty(f => f.ItemName, itemName)
                .SetProperty(f => f.Description, description)
                .SetProperty(f => f.Location, location)
                .SetProperty(f => f.DateFound, dateFound));

        return changedRows == 1;
    }

    public void Add(FoundItem foundItem)
    {
        _db.FoundItems.Add(foundItem);
    }

    public void Remove(FoundItem foundItem)
    {
        _db.FoundItems.Remove(foundItem);
    }
}
