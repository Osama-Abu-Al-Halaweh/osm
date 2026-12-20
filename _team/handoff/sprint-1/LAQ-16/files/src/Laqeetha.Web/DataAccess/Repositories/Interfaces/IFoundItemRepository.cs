using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Repositories.Interfaces;

public interface IFoundItemRepository
{
    Task<FoundItem?> GetByIdAsync(int foundItemId);

    // Every filter is optional (null = no filter). Newest DateFound first.
    Task<List<FoundItem>> SearchAsync(
        string? status,
        string? keyword,
        string? location,
        DateOnly? dateFrom,
        DateOnly? dateTo);

    // True if the item has at least one claim in any status.
    Task<bool> HasClaimsAsync(int foundItemId);

    void Add(FoundItem foundItem);

    void Remove(FoundItem foundItem);
}
