using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.Business.Services;

// All Claim business rules. The controller only passes the request and returns the result.
public class ClaimService : IClaimService
{
    private const int ProofDetailsMaxLength = 2000;

    // The exact Claim status values (the Officer filter accepts only these).
    private static readonly string[] ClaimStatuses =
    {
        ClaimStatus.Pending, ClaimStatus.Approved, ClaimStatus.Rejected, ClaimStatus.Closed
    };

    private readonly IClaimRepository _claims;
    private readonly IFoundItemRepository _foundItems;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;
    private readonly INotificationRepository _notifications;
    private readonly INotificationFactory _notificationFactory;

    public ClaimService(
        IClaimRepository claims,
        IFoundItemRepository foundItems,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        TimeProvider clock,
        INotificationRepository notifications,
        INotificationFactory notificationFactory)
    {
        _claims = claims;
        _foundItems = foundItems;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
        _notifications = notifications;
        _notificationFactory = notificationFactory;
    }

    // FR-16 / EP-17. The controller allows Students only (an Officer gets 403).
    // Check order (API-D2): 404 item missing -> 400 invalid proof -> 409 ITEM_NOT_AVAILABLE -> 409 CLAIM_ALREADY_PENDING.
    // Everything runs in ONE transaction whose FIRST data access is the TT-13 item-row lock (item row, then Claim rows).
    // So a Submit and an Approve on the same item run one after the other: the status read here cannot change before the commit.
    public async Task<ClaimResponse> SubmitAsync(ClaimRequest request)
    {
        // Without an item id there is nothing to look up: 400 next to the field.
        if (request.FoundItemId == null)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Please choose the found item you want to claim.", "foundItemId");
        }

        // If anything below throws, the transaction is disposed without a commit: it rolls back and releases the lock.
        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        var item = await _foundItems.LockByIdAsync(request.FoundItemId.Value);
        if (item == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The found item was not found.");
        }

        var proofDetails = ValidateProofDetails(request.ProofDetails);

        if (item.Status != FoundItemStatus.Available)
        {
            throw new BusinessRuleException(ErrorCodes.ItemNotAvailable,
                "This found item is no longer available, so it cannot be claimed.");
        }

        // One Pending claim per Student and item. Rejected or Closed claims do not count: the Student may claim again.
        if (await _claims.HasPendingClaimAsync(item.FoundItemId, _currentUser.UserId))
        {
            throw new BusinessRuleException(ErrorCodes.ClaimAlreadyPending,
                "You already have a pending claim on this item.");
        }

        var claim = new Claim
        {
            FoundItemId = item.FoundItemId,
            FoundItem = item,
            ClaimantId = _currentUser.UserId,
            ProofDetails = proofDetails,
            Status = ClaimStatus.Pending,
            CreatedAt = _clock.GetUtcNow().UtcDateTime
        };

        _claims.Add(claim);
        await _unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync();

        return ToResponse(claim);
    }

    // FR-17 / EP-18. The controller allows Students only; only the caller's claims are returned, newest first.
    // itemStatus is the item's CURRENT status, so Reserved and Returned items still show their name and status.
    public async Task<ListResponse<ClaimResponse>> GetMyClaimsAsync()
    {
        var claims = await _claims.GetByClaimantAsync(_currentUser.UserId);
        return new ListResponse<ClaimResponse>(claims.Select(ToResponse).ToList());
    }

    // FR-18 / EP-19. The controller allows Officers only. Every claim with the claimant, newest first.
    // status is optional (empty = all); otherwise it must be exactly Pending, Approved, Rejected or Closed -> else 400.
    public async Task<ListResponse<ClaimResponse>> GetAllAsync(string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ClaimStatuses.Contains(status))
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed,
                "Status must be one of: Pending, Approved, Rejected, Closed.", "status");
        }

        var claims = await _claims.GetAllAsync(string.IsNullOrWhiteSpace(status) ? null : status);
        return new ListResponse<ClaimResponse>(claims.Select(ToOfficerResponse).ToList());
    }

    // FR-17 / EP-20 (reused by FR-18). Any logged-in user reaches this; the rules decide:
    // missing -> 404; another Student's claim -> 403 with no claim data (API-D3);
    // Officers may read every claim, with the claimant's name and Student ID.
    public async Task<ClaimResponse> GetByIdAsync(int claimId)
    {
        var claim = await _claims.GetByIdAsync(claimId);
        if (claim == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The claim was not found.");
        }

        if (_currentUser.IsOfficer)
        {
            return ToOfficerResponse(claim);
        }

        if (claim.ClaimantId != _currentUser.UserId)
        {
            throw new BusinessRuleException(ErrorCodes.Forbidden, "You do not have permission to do this.");
        }

        return ToResponse(claim);
    }

    // FR-19 / EP-21. The controller allows Officers only (a Student gets 403).
    // Check order (API-D2): 404 claim missing -> 409 CLAIM_NOT_PENDING -> 409 ITEM_NOT_AVAILABLE.
    // ONE transaction whose FIRST data access is the TT-13 item-row lock, found through the claim (LockByClaimIdAsync).
    // A Submit, a Reject, a Handover or another Approve on the same item waits until this one commits,
    // so two approvals can never both succeed and no Pending claim is left on a Reserved item.
    // Everything below is saved together; a 409 throws before anything is saved, so nothing changes.
    public async Task<ClaimResponse> ApproveAsync(int claimId)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        var item = await _foundItems.LockByClaimIdAsync(claimId);
        var claim = item == null ? null : await _claims.GetByIdAsync(claimId);
        if (item == null || claim == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The claim was not found.");
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            throw new BusinessRuleException(ErrorCodes.ClaimNotPending,
                "Only a pending claim can be approved. This claim was already decided or closed.");
        }

        if (item.Status != FoundItemStatus.Available)
        {
            throw new BusinessRuleException(ErrorCodes.ItemNotAvailable,
                "This found item is no longer available, so the claim cannot be approved.");
        }

        // BR-13: the claim is Approved by the caller (from the cookie) at the current time; the item is Reserved.
        claim.Status = ClaimStatus.Approved;
        claim.ReviewedById = _currentUser.UserId;
        claim.ReviewedAt = _clock.GetUtcNow().UtcDateTime;
        item.Status = FoundItemStatus.Reserved;
        _notifications.Add(_notificationFactory.Create(claim, NotificationType.ClaimApproved));

        // BR-14 / BR-15: every OTHER Pending claim on this item is Closed (no reviewer: CK_Claim_Review),
        // and its Student gets a ClaimClosed notification. Rejected and Closed claims stay as they are.
        var claimsOnItem = await _claims.GetByFoundItemAsync(item.FoundItemId);
        foreach (var other in claimsOnItem.Where(c => c.ClaimId != claim.ClaimId && c.Status == ClaimStatus.Pending))
        {
            other.Status = ClaimStatus.Closed;
            _notifications.Add(_notificationFactory.Create(other, NotificationType.ClaimClosed));
        }

        await _unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync();

        return ToOfficerResponse(claim);
    }

    // FR-20 / EP-22. The controller allows Officers only (a Student gets 403).
    // Check order (API-D2): 404 claim missing -> 409 CLAIM_NOT_PENDING.
    // The same transaction and the same item-row lock as ApproveAsync, taken FIRST. The claim is read only after the lock,
    // so a reject can never overwrite a claim that an approval closed at the same moment: it sees Closed and gets 409.
    // The item status does not change.
    public async Task<ClaimResponse> RejectAsync(int claimId)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        var item = await _foundItems.LockByClaimIdAsync(claimId);
        var claim = item == null ? null : await _claims.GetByIdAsync(claimId);
        if (item == null || claim == null)
        {
            throw new BusinessRuleException(ErrorCodes.NotFound, "The claim was not found.");
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            throw new BusinessRuleException(ErrorCodes.ClaimNotPending,
                "Only a pending claim can be rejected. This claim was already decided or closed.");
        }

        // The reviewer is the caller (from the cookie); the time comes from the clock.
        claim.Status = ClaimStatus.Rejected;
        claim.ReviewedById = _currentUser.UserId;
        claim.ReviewedAt = _clock.GetUtcNow().UtcDateTime;

        // One ClaimRejected notification; its fixed text comes from NotificationMessages (API-D6).
        _notifications.Add(_notificationFactory.Create(claim, NotificationType.ClaimRejected));

        await _unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync();

        return ToOfficerResponse(claim);
    }

    // Proof details are mandatory (not only spaces) and at most 2000 characters (after trimming).
    private static string ValidateProofDetails(string? proofDetails)
    {
        string? message = null;
        if (string.IsNullOrWhiteSpace(proofDetails))
        {
            message = "Proof details are required.";
        }
        else if (proofDetails.Trim().Length > ProofDetailsMaxLength)
        {
            message = $"Proof details must be at most {ProofDetailsMaxLength} characters.";
        }

        if (message != null)
        {
            throw new BusinessRuleException(ErrorCodes.ValidationFailed, message, "proofDetails");
        }

        return proofDetails!.Trim();
    }

    // The Student view. The claim's found item must be loaded (the repository includes it).
    private static ClaimResponse ToResponse(Claim claim)
    {
        return new ClaimResponse
        {
            Id = claim.ClaimId,
            FoundItemId = claim.FoundItemId,
            ItemName = claim.FoundItem!.ItemName,
            ClaimStatus = claim.Status,
            ItemStatus = claim.FoundItem.Status,
            ProofDetails = claim.ProofDetails,
            // SQL Server does not store the kind of a DateTime; the value is UTC, so mark it as UTC ("...Z").
            CreatedAt = DateTime.SpecifyKind(claim.CreatedAt, DateTimeKind.Utc)
        };
    }

    // The Officer view adds the claimant and the review time (the repository loads the claimant with the claim).
    private static ClaimResponse ToOfficerResponse(Claim claim)
    {
        var response = ToResponse(claim);
        response.Claimant = new ClaimantResponse
        {
            FirstName = claim.Claimant!.FirstName,
            LastName = claim.Claimant.LastName,
            StudentId = claim.Claimant.StudentId
        };
        response.ReviewedAt = claim.ReviewedAt == null
            ? null
            : DateTime.SpecifyKind(claim.ReviewedAt.Value, DateTimeKind.Utc);
        return response;
    }
}
