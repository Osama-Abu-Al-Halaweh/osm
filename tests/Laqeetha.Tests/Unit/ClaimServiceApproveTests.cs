using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-19 rules with mocked repositories: the item-row lock comes first, then 404 -> 409 CLAIM_NOT_PENDING -> 409 ITEM_NOT_AVAILABLE;
// on success everything is saved once and committed, with notifications built by the factory.
public class ClaimServiceApproveTests
{
    private readonly Mock<IClaimRepository> _claims = new();
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDbContextTransaction> _transaction = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly Mock<INotificationRepository> _notifications = new();
    private readonly Mock<INotificationFactory> _notificationFactory = new();
    private readonly TestTimeProvider _clock = new();
    private readonly List<string> _calls = new();
    private readonly List<Notification> _added = new();
    private readonly FoundItem _item = new() { FoundItemId = 5, ItemName = "Black Wallet", Status = FoundItemStatus.Available };
    private readonly Claim _claim;
    private readonly Claim _otherPending;
    private readonly Claim _otherRejected;

    public ClaimServiceApproveTests()
    {
        _claim = NewClaim(9, 12, ClaimStatus.Pending);
        _otherPending = NewClaim(10, 13, ClaimStatus.Pending);
        _otherRejected = NewClaim(11, 14, ClaimStatus.Rejected);

        _currentUser.Setup(u => u.UserId).Returns(40);
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 23, 10, 0, 0, TimeSpan.Zero));

        _unitOfWork.Setup(u => u.BeginTransactionAsync())
            .Callback(() => _calls.Add("BeginTransaction")).ReturnsAsync(_transaction.Object);
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).Callback(() => _calls.Add("Lock")).ReturnsAsync(_item);
        _claims.Setup(r => r.GetByIdAsync(9)).Callback(() => _calls.Add("GetClaim")).ReturnsAsync(_claim);
        _claims.Setup(r => r.GetByFoundItemAsync(5)).Callback(() => _calls.Add("GetClaimsOnItem"))
            .ReturnsAsync(new List<Claim> { _claim, _otherPending, _otherRejected });
        _notificationFactory.Setup(f => f.Create(It.IsAny<Claim>(), It.IsAny<string>()))
            .Returns((Claim c, string type) => new Notification { ClaimId = c.ClaimId, RecipientId = c.ClaimantId, Type = type });
        _notifications.Setup(r => r.Add(It.IsAny<Notification>())).Callback<Notification>(n => _added.Add(n));
        _unitOfWork.Setup(u => u.SaveChangesAsync()).Callback(() => _calls.Add("Save")).ReturnsAsync(1);
        _transaction.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _calls.Add("Commit")).Returns(Task.CompletedTask);
    }

    private Claim NewClaim(int claimId, int claimantId, string status)
    {
        return new Claim
        {
            ClaimId = claimId,
            FoundItemId = 5,
            ClaimantId = claimantId,
            ProofDetails = "Initials inside.",
            Status = status,
            CreatedAt = new DateTime(2026, 12, 20, 8, 0, 0),
            FoundItem = _item,
            Claimant = new User { Id = claimantId, FirstName = "Sara", LastName = "Haddad", StudentId = "S" + claimantId }
        };
    }

    private ClaimService CreateService()
    {
        return new ClaimService(_claims.Object, _foundItems.Object, _unitOfWork.Object, _currentUser.Object, _clock,
            _notifications.Object, _notificationFactory.Object);
    }

    [Fact]
    public async Task Valid_LocksFirst_ApprovesReservesClosesOthers_SavesOnceAndCommits()
    {
        var response = await CreateService().ApproveAsync(9);

        Assert.Equal(new[] { "BeginTransaction", "Lock", "GetClaim", "GetClaimsOnItem", "Save", "Commit" }, _calls);
        Assert.Equal(ClaimStatus.Approved, _claim.Status);
        Assert.Equal(40, _claim.ReviewedById);
        Assert.Equal(new DateTime(2026, 12, 23, 10, 0, 0), _claim.ReviewedAt);
        Assert.Equal(FoundItemStatus.Reserved, _item.Status);
        Assert.Equal(ClaimStatus.Closed, _otherPending.Status);
        Assert.Null(_otherPending.ReviewedById);
        Assert.Equal(ClaimStatus.Rejected, _otherRejected.Status);
        Assert.Equal("Approved", response.ClaimStatus);
        Assert.Equal("Reserved", response.ItemStatus);
        Assert.NotNull(response.Claimant);
    }

    [Fact]
    public async Task Valid_NotificationsComeFromTheFactory_ApprovedAndClosed()
    {
        await CreateService().ApproveAsync(9);

        _notificationFactory.Verify(f => f.Create(_claim, NotificationType.ClaimApproved), Times.Once);
        _notificationFactory.Verify(f => f.Create(_otherPending, NotificationType.ClaimClosed), Times.Once);
        _notificationFactory.Verify(f => f.Create(_otherRejected, It.IsAny<string>()), Times.Never);
        Assert.Equal(2, _added.Count);
    }

    [Fact]
    public async Task MissingClaim_Throws404_WithoutReadingTheClaim()
    {
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).ReturnsAsync((FoundItem?)null);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ApproveAsync(9));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
        _claims.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotPending_Throws409_AndSavesNothing(string status)
    {
        _claim.Status = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ApproveAsync(9));

        Assert.Equal(ErrorCodes.ClaimNotPending, error.Code);
        AssertNothingSaved();
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task ItemNotAvailable_Throws409_AndSavesNothing(string itemStatus)
    {
        _item.Status = itemStatus;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ApproveAsync(9));

        Assert.Equal(ErrorCodes.ItemNotAvailable, error.Code);
        Assert.Equal(itemStatus, _item.Status);
        AssertNothingSaved();
    }

    private void AssertNothingSaved()
    {
        Assert.Equal(ClaimStatus.Pending, _otherPending.Status);
        Assert.Empty(_added);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
