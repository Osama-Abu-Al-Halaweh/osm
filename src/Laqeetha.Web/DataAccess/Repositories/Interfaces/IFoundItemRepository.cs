using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface IFoundItemRepository
{
    Task<FoundItem?> GetByIdAsync(int foundItemId);

    // TT-13 item-row lock. Reads the item AND locks its row until the current transaction ends
    // (commit or rollback). Call it inside IUnitOfWork.BeginTransactionAsync, as the FIRST data access.
    // A second transaction that asks for the same lock waits until the first one ends.
    // Returns null when the item does not exist.
    Task<FoundItem?> LockByIdAsync(int foundItemId);

    // Every filter is optional (null = no filter). Newest DateFound first.
    Task<List<FoundItem>> SearchAsync(
        string? status,
        string? keyword,
        string? location,
        DateOnly? dateFrom,
        DateOnly? dateTo);

    // True if the item has at least one claim in any status.
    Task<bool> HasClaimsAsync(int foundItemId);

    // Saves the new details ONLY if the item is still Available (one conditional UPDATE).
    // Returns false when no row was changed (the item is missing or no longer Available).
    Task<bool> UpdateIfAvailableAsync(int foundItemId, string itemName, string description, string location, DateOnly dateFound);

    void Add(FoundItem foundItem);

    void Remove(FoundItem foundItem);
}
