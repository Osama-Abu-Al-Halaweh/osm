using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Claim rules. The caller always comes from ICurrentUser (the cookie).
public interface IClaimService
{
    // FR-16: a Student claims an Available found item with proof details (saved as Pending).
    Task<ClaimResponse> SubmitAsync(ClaimRequest request);
}
