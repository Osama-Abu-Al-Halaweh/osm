using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// All handover rules (FR-22, BR-16, BR-17, API-D5). The controller only passes the request and returns the result.
public class HandoverService : IHandoverService
{
    private readonly IHandoverRepository _handovers;
    private readonly IClaimRepository _claims;
    private readonly IFoundItemRepository _foundItems;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;

    public HandoverService(
        IHandoverRepository handovers,
        IClaimRepository claims,
        IFoundItemRepository foundItems,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider clock)
    {
        _handovers = handovers;
        _claims = claims;
        _foundItems = foundItems;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    // EP-26. The controller allows Officers only (a Student gets 403).
    // Check order (API-D2): 404 claim missing -> 400 HANDOVER_NOT_CONFIRMED -> 409 CLAIM_NOT_APPROVED -> 409 ITEM_NOT_RESERVED.
    // ONE transaction whose FIRST data access is the TT-13 item-row lock (found through the claim), so two handovers
    // of the same item run one after the other: the second one sees the item Returned and gets 409.
    public async Task<HandoverResponse> RecordAsync(HandoverRequest request)
    {
        // Without a claim id there is nothing to look up: 400 next to the field.
        if (request.ClaimId == null)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Please choose the claim of the handover.", "claimId");
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        var item = await _foundItems.LockByClaimIdAsync(request.ClaimId.Value);
        var claim = item == null ? null : await _claims.GetByIdAsync(request.ClaimId.Value);
        if (item == null || claim == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The claim was not found.");
        }

        // API-D5: the Officer must have pressed "Confirm Recipient Identity" (identityConfirmed: true, not stored).
        if (request.IdentityConfirmed != true)
        {
            throw new BusinessRuleException(ErrorCodes.HandoverNotConfirmed,
                "Please confirm the recipient's identity before completing the handover.", "identityConfirmed");
        }

        if (claim.Status != ClaimStatus.Approved)
        {
            throw new BusinessRuleException(ErrorCodes.ClaimNotApproved,
                "Only an approved claim can be handed over.");
        }

        if (item.Status != FoundItemStatus.Reserved)
        {
            throw new BusinessRuleException(ErrorCodes.ItemNotReserved,
                "This item is not reserved for this claim, so it cannot be handed over. It may already be returned.");
        }

        // BR-16 / BR-17: the handover records the claim, the Officer (the caller) and the time; the item becomes Returned.
        // The claim stays Approved (only Pending and Closed claims have no reviewer: CK_Claim_Review).
        var handover = new Handover
        {
            ClaimId = claim.ClaimId,
            OfficerId = _currentUser.UserId,
            HandoverAt = _clock.GetUtcNow().UtcDateTime
        };
        _handovers.Add(handover);
        item.Status = FoundItemStatus.Returned;

        await _unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync();

        return new HandoverResponse
        {
            Id = handover.HandoverId,
            ClaimId = handover.ClaimId,
            OfficerId = handover.OfficerId,
            HandoverAt = DateTime.SpecifyKind(handover.HandoverAt, DateTimeKind.Utc)
        };
    }
}
