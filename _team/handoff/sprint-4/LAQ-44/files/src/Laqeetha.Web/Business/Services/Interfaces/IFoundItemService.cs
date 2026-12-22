using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Found Item rules (BR-08). The caller always comes from ICurrentUser (the cookie).
public interface IFoundItemService
{
    // FR-12: an Officer registers a found item (status Available).
    Task<FoundItemResponse> CreateAsync(FoundItemRequest request);

    // FR-15: search with optional filters. Students see Available items only; Officers see every status.
    Task<ListResponse<FoundItemResponse>> SearchAsync(FoundItemSearchRequest request);

    // FR-15: one item. A Student gets 404 for an item that is not Available (API-D3).
    Task<FoundItemResponse> GetByIdAsync(int foundItemId);

    // FR-13: an Officer edits an item while it is Available.
    Task<FoundItemResponse> UpdateAsync(int foundItemId, FoundItemRequest request);

    // FR-14: an Officer deletes an item that is Available and has no claims.
    Task DeleteAsync(int foundItemId);
}
