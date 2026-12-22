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

    // The same TT-13 item-row lock, for operations that receive a claim id (Approve, Reject, Handover).
    // One statement finds the claim's item and locks the item row; the claim is NOT read or locked before.
    // Call it inside a transaction as the FIRST data access, then read the claim.
    // Returns null when the claim does not exist.
    Task<FoundItem?> LockByClaimIdAsync(int claimId);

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
