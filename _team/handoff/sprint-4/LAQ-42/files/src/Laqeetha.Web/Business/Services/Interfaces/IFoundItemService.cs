using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Found Item rules (BR-08). The caller always comes from ICurrentUser (the cookie).
public interface IFoundItemService
{
    // FR-12: an Officer registers a found item (status Available).
    Task<FoundItemResponse> CreateAsync(FoundItemRequest request);
}
