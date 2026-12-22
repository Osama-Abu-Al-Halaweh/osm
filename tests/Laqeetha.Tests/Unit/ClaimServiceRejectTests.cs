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

// FR-20 rules with mocked repositories: the item-row lock comes first, then 404 -> 409 CLAIM_NOT_PENDING;
// on success the claim is Rejected, one ClaimRejected notification is built by the factory, the item does not change.
public class ClaimServiceRejectTests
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
    private readonly FoundItem _item = new() { FoundItemId = 5, ItemName = "Black Wallet", Status = FoundItemStatus.Available };
    private readonly Claim _claim;

    public ClaimServiceRejectTests()
    {
        _claim = new Claim
        {
            ClaimId = 9,
            FoundItemId = 5,
            ClaimantId = 12,
            ProofDetails = "Initials inside.",
            Status = ClaimStatus.Pending,
            CreatedAt = new DateTime(2026, 12, 20, 8, 0, 0),
            FoundItem = _item,
            Claimant = new User { Id = 12, FirstName = "Sara", LastName = "Haddad", StudentId = "S1001" }
        };

        _currentUser.Setup(u => u.UserId).Returns(40);
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 23, 11, 0, 0, TimeSpan.Zero));

        _unitOfWork.Setup(u => u.BeginTransactionAsync())
            .Callback(() => _calls.Add("BeginTransaction")).ReturnsAsync(_transaction.Object);
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).Callback(() => _calls.Add("Lock")).ReturnsAsync(_item);
        _claims.Setup(r => r.GetByIdAsync(9)).Callback(() => _calls.Add("GetClaim")).ReturnsAsync(_claim);
        _notificationFactory.Setup(f => f.Create(It.IsAny<Claim>(), It.IsAny<string>()))
            .Returns((Claim c, string type) => new Notification { ClaimId = c.ClaimId, RecipientId = c.ClaimantId, Type = type });
        _notifications.Setup(r => r.Add(It.IsAny<Notification>())).Callback(() => _calls.Add("AddNotification"));
        _unitOfWork.Setup(u => u.SaveChangesAsync()).Callback(() => _calls.Add("Save")).ReturnsAsync(1);
        _transaction.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _calls.Add("Commit")).Returns(Task.CompletedTask);
    }

    private ClaimService CreateService()
    {
        return new ClaimService(_claims.Object, _foundItems.Object, _unitOfWork.Object, _currentUser.Object, _clock,
            _notifications.Object, _notificationFactory.Object);
    }

    [Fact]
    public async Task Valid_LocksFirst_RejectsWithReviewerAndTime_OneNotification_ItemUnchanged()
    {
        var response = await CreateService().RejectAsync(9);

        Assert.Equal(new[] { "BeginTransaction", "Lock", "GetClaim", "AddNotification", "Save", "Commit" }, _calls);
        Assert.Equal(ClaimStatus.Rejected, _claim.Status);
        Assert.Equal(40, _claim.ReviewedById);
        Assert.Equal(new DateTime(2026, 12, 23, 11, 0, 0), _claim.ReviewedAt);
        Assert.Equal(FoundItemStatus.Available, _item.Status);
        _notificationFactory.Verify(f => f.Create(_claim, NotificationType.ClaimRejected), Times.Once);
        _notificationFactory.VerifyNoOtherCalls();
        Assert.Equal("Rejected", response.ClaimStatus);
    }

    [Fact]
    public async Task MissingClaim_Throws404()
    {
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).ReturnsAsync((FoundItem?)null);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RejectAsync(9));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotPending_Throws409_AndSavesNothing(string status)
    {
        _claim.Status = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RejectAsync(9));

        Assert.Equal(ErrorCodes.ClaimNotPending, error.Code);
        Assert.Equal(status, _claim.Status);
        _notifications.Verify(r => r.Add(It.IsAny<Notification>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
