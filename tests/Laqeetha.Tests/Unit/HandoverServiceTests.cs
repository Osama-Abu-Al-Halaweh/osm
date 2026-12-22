using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-22 rules with mocked repositories: 400 claimId -> lock first -> 404 -> 400 HANDOVER_NOT_CONFIRMED
// -> 409 CLAIM_NOT_APPROVED -> 409 ITEM_NOT_RESERVED; on success the handover and item Returned are saved together.
public class HandoverServiceTests
{
    private readonly Mock<IHandoverRepository> _handovers = new();
    private readonly Mock<IClaimRepository> _claims = new();
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDbContextTransaction> _transaction = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly TestTimeProvider _clock = new();
    private readonly List<string> _calls = new();
    private readonly FoundItem _item = new() { FoundItemId = 5, ItemName = "Black Wallet", Status = FoundItemStatus.Reserved };
    private readonly Claim _claim;
    private Handover? _added;

    public HandoverServiceTests()
    {
        _claim = new Claim { ClaimId = 9, FoundItemId = 5, ClaimantId = 12, Status = ClaimStatus.Approved, FoundItem = _item };

        _currentUser.Setup(u => u.UserId).Returns(40);
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 23, 12, 30, 0, TimeSpan.Zero));

        _unitOfWork.Setup(u => u.BeginTransactionAsync())
            .Callback(() => _calls.Add("BeginTransaction")).ReturnsAsync(_transaction.Object);
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).Callback(() => _calls.Add("Lock")).ReturnsAsync(_item);
        _claims.Setup(r => r.GetByIdAsync(9)).Callback(() => _calls.Add("GetClaim")).ReturnsAsync(_claim);
        _handovers.Setup(r => r.Add(It.IsAny<Handover>())).Callback<Handover>(h => { _added = h; _calls.Add("AddHandover"); });
        _unitOfWork.Setup(u => u.SaveChangesAsync()).Callback(() => _calls.Add("Save")).ReturnsAsync(1);
        _transaction.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _calls.Add("Commit")).Returns(Task.CompletedTask);
    }

    private HandoverService CreateService()
    {
        return new HandoverService(_handovers.Object, _claims.Object, _foundItems.Object, _unitOfWork.Object,
            _currentUser.Object, _clock);
    }

    private static HandoverRequest Request(bool? identityConfirmed = true, int? claimId = 9)
    {
        return new HandoverRequest { ClaimId = claimId, IdentityConfirmed = identityConfirmed };
    }

    [Fact]
    public async Task Valid_LocksFirst_RecordsOfficerAndTime_ItemReturned_SavesOnceAndCommits()
    {
        var response = await CreateService().RecordAsync(Request());

        Assert.Equal(new[] { "BeginTransaction", "Lock", "GetClaim", "AddHandover", "Save", "Commit" }, _calls);
        Assert.NotNull(_added);
        Assert.Equal(9, _added.ClaimId);
        Assert.Equal(40, _added.OfficerId);
        Assert.Equal(new DateTime(2026, 12, 23, 12, 30, 0), _added.HandoverAt);
        Assert.Equal(FoundItemStatus.Returned, _item.Status);
        Assert.Equal(ClaimStatus.Approved, _claim.Status);
        Assert.Equal(40, response.OfficerId);
        Assert.Equal(DateTimeKind.Utc, response.HandoverAt.Kind);
    }

    [Fact]
    public async Task MissingClaimId_Throws400_BeforeTheTransaction()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RecordAsync(Request(claimId: null)));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Empty(_calls);
    }

    [Fact]
    public async Task MissingClaim_Throws404()
    {
        _foundItems.Setup(r => r.LockByClaimIdAsync(9)).ReturnsAsync((FoundItem?)null);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RecordAsync(Request(false)));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
        AssertNothingSaved();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public async Task NotConfirmed_Throws400HandoverNotConfirmed(bool? identityConfirmed)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RecordAsync(Request(identityConfirmed)));

        Assert.Equal(ErrorCodes.HandoverNotConfirmed, error.Code);
        Assert.Equal(FoundItemStatus.Reserved, _item.Status);
        AssertNothingSaved();
    }

    [Theory]
    [InlineData(ClaimStatus.Pending)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotApproved_Throws409(string status)
    {
        _claim.Status = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RecordAsync(Request()));

        Assert.Equal(ErrorCodes.ClaimNotApproved, error.Code);
        AssertNothingSaved();
    }

    [Theory]
    [InlineData(FoundItemStatus.Available)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task ItemNotReserved_Throws409(string itemStatus)
    {
        _item.Status = itemStatus;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().RecordAsync(Request()));

        Assert.Equal(ErrorCodes.ItemNotReserved, error.Code);
        Assert.Equal(itemStatus, _item.Status);
        AssertNothingSaved();
    }

    private void AssertNothingSaved()
    {
        Assert.Null(_added);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
