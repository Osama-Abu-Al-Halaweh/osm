using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Claim rules. The caller always comes from ICurrentUser (the cookie).
public interface IClaimService
{
    // FR-16: a Student claims an Available found item with proof details (saved as Pending).
    Task<ClaimResponse> SubmitAsync(ClaimRequest request);

    // FR-17: the caller's own claims, newest first, with the item name and the item's current status.
    Task<ListResponse<ClaimResponse>> GetMyClaimsAsync();

    // FR-17: one claim. Owner Student or any Officer; another Student gets 403 (API-D3).
    Task<ClaimResponse> GetByIdAsync(int claimId);
}
