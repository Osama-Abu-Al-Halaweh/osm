using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Claim rules. The caller always comes from ICurrentUser (the cookie).
public interface IClaimService
{
    // FR-16: a Student claims an Available found item with proof details (saved as Pending).
    Task<ClaimResponse> SubmitAsync(ClaimRequest request);

    // FR-17: the caller's own claims, newest first, with the item name and the item's current status.
    Task<ListResponse<ClaimResponse>> GetMyClaimsAsync();

    // FR-18: every claim for Officers, newest first, optionally only one status (400 for an unknown status).
    Task<ListResponse<ClaimResponse>> GetAllAsync(string? status);

    // FR-17 / FR-18: one claim. Owner Student or any Officer (Officers also get the claimant); another Student gets 403.
    Task<ClaimResponse> GetByIdAsync(int claimId);

    // FR-19: an Officer approves a Pending claim on an Available item. Claim Approved, item Reserved,
    // the other Pending claims on the item Closed, notifications for every affected Student; all in one transaction.
    Task<ClaimResponse> ApproveAsync(int claimId);

    // FR-20: an Officer rejects a Pending claim. Claim Rejected, one ClaimRejected notification; the item does not change.
    Task<ClaimResponse> RejectAsync(int claimId);
}
