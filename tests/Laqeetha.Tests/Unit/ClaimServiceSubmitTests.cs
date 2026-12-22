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

// FR-16 rules with mocked repositories: the lock comes first, then 404 -> 400 -> 409 ITEM_NOT_AVAILABLE -> 409 CLAIM_ALREADY_PENDING.
public class ClaimServiceSubmitTests
{
    private readonly Mock<IClaimRepository> _claims = new();
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IDbContextTransaction> _transaction = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly TestTimeProvider _clock = new();
    private readonly List<string> _calls = new();
    private readonly FoundItem _item = new()
    {
        FoundItemId = 5,
        ItemName = "Black Wallet",
        Description = "Leather wallet.",
        Location = "Library",
        DateFound = new DateOnly(2026, 12, 1),
        Status = FoundItemStatus.Available
    };

    public ClaimServiceSubmitTests()
    {
        _currentUser.Setup(u => u.UserId).Returns(12);
        _currentUser.Setup(u => u.IsStudent).Returns(true);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 22, 9, 30, 0, TimeSpan.Zero));

        // Every call is written to _calls, so a test can check the order.
        _unitOfWork.Setup(u => u.BeginTransactionAsync())
            .Callback(() => _calls.Add("BeginTransaction")).ReturnsAsync(_transaction.Object);
        _foundItems.Setup(r => r.LockByIdAsync(5)).Callback(() => _calls.Add("Lock")).ReturnsAsync(_item);
        _claims.Setup(r => r.HasPendingClaimAsync(5, 12)).Callback(() => _calls.Add("HasPending")).ReturnsAsync(false);
        _claims.Setup(r => r.Add(It.IsAny<Claim>())).Callback(() => _calls.Add("Add"));
        _unitOfWork.Setup(u => u.SaveChangesAsync()).Callback(() => _calls.Add("Save")).ReturnsAsync(1);
        _transaction.Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _calls.Add("Commit")).Returns(Task.CompletedTask);
    }

    private ClaimService CreateService()
    {
        return new ClaimService(_claims.Object, _foundItems.Object, _unitOfWork.Object, _currentUser.Object, _clock,
            new Mock<INotificationRepository>().Object, new Mock<INotificationFactory>().Object);
    }

    private static ClaimRequest Request(string? proofDetails = "My initials are inside.", int? foundItemId = 5)
    {
        return new ClaimRequest { FoundItemId = foundItemId, ProofDetails = proofDetails };
    }

    [Fact]
    public async Task Valid_TakesTheLockFirst_SavesAPendingClaimOfTheCaller_AndCommits()
    {
        Claim? saved = null;
        _claims.Setup(r => r.Add(It.IsAny<Claim>())).Callback<Claim>(c => { saved = c; _calls.Add("Add"); });

        var response = await CreateService().SubmitAsync(Request("  My initials are inside.  "));

        Assert.Equal(new[] { "BeginTransaction", "Lock", "HasPending", "Add", "Save", "Commit" }, _calls);
        Assert.NotNull(saved);
        Assert.Equal(12, saved.ClaimantId);
        Assert.Equal(5, saved.FoundItemId);
        Assert.Equal(ClaimStatus.Pending, saved.Status);
        Assert.Equal("My initials are inside.", saved.ProofDetails);
        Assert.Equal(new DateTime(2026, 12, 22, 9, 30, 0), saved.CreatedAt);
        Assert.Equal("Black Wallet", response.ItemName);
        Assert.Equal("Pending", response.ClaimStatus);
        Assert.Equal("Available", response.ItemStatus);
        Assert.Equal(DateTimeKind.Utc, response.CreatedAt.Kind);
    }

    [Fact]
    public async Task MissingFoundItemId_Throws400_BeforeStartingATransaction()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request(foundItemId: null)));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.True(error.Errors!.ContainsKey("foundItemId"));
        Assert.Empty(_calls);
    }

    [Theory]
    [InlineData("My proof")]
    [InlineData("")]
    public async Task MissingItem_Throws404_EvenWithEmptyProof(string proofDetails)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request(proofDetails, 99)));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
        Assert.DoesNotContain("Add", _calls);
        Assert.DoesNotContain("Commit", _calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task EmptyProof_Throws400NextToTheField_AndSavesNothing(string? proofDetails)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request(proofDetails)));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.True(error.Errors!.ContainsKey("proofDetails"));
        Assert.Equal(new[] { "BeginTransaction", "Lock" }, _calls);
    }

    [Fact]
    public async Task ProofLongerThan2000_Throws400()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request(new string('x', 2001))));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Equal(new[] { "Proof details must be at most 2000 characters." }, error.Errors!["proofDetails"]);
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task NotAvailable_Throws409NotAvailable_BeforeCheckingPendingClaims(string status)
    {
        _item.Status = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request()));

        Assert.Equal(ErrorCodes.ItemNotAvailable, error.Code);
        Assert.Equal(new[] { "BeginTransaction", "Lock" }, _calls);
    }

    [Fact]
    public async Task AlreadyPending_Throws409ClaimAlreadyPending_AndSavesNothing()
    {
        _claims.Setup(r => r.HasPendingClaimAsync(5, 12)).Callback(() => _calls.Add("HasPending")).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().SubmitAsync(Request()));

        Assert.Equal(ErrorCodes.ClaimAlreadyPending, error.Code);
        Assert.Equal(new[] { "BeginTransaction", "Lock", "HasPending" }, _calls);
    }
}
