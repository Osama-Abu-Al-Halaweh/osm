using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-18 rules with mocked repositories: the status filter, 400 for an unknown status, and the Officer view.
public class ClaimServiceReviewTests
{
    private readonly Mock<IClaimRepository> _claims = new();
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    public ClaimServiceReviewTests()
    {
        _currentUser.Setup(u => u.UserId).Returns(40);
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _claims.Setup(r => r.GetAllAsync(It.IsAny<string?>())).ReturnsAsync(new List<Claim>());
    }

    private ClaimService CreateService()
    {
        return new ClaimService(_claims.Object, _foundItems.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider(),
            new Mock<INotificationRepository>().Object, new Mock<INotificationFactory>().Object);
    }

    private static Claim ReviewedClaim()
    {
        return new Claim
        {
            ClaimId = 9,
            FoundItemId = 5,
            ClaimantId = 12,
            ProofDetails = "Initials inside.",
            Status = ClaimStatus.Approved,
            CreatedAt = new DateTime(2026, 12, 20, 8, 0, 0),
            ReviewedById = 40,
            ReviewedAt = new DateTime(2026, 12, 21, 10, 0, 0),
            FoundItem = new FoundItem { FoundItemId = 5, ItemName = "Black Wallet", Status = FoundItemStatus.Reserved },
            Claimant = new User { Id = 12, FirstName = "Sara", LastName = "Haddad", StudentId = "S1001" }
        };
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("  ", null)]
    [InlineData("Pending", "Pending")]
    [InlineData("Approved", "Approved")]
    [InlineData("Rejected", "Rejected")]
    [InlineData("Closed", "Closed")]
    public async Task All_PassesTheStatusFilterToTheRepository(string? status, string? expected)
    {
        await CreateService().GetAllAsync(status);

        _claims.Verify(r => r.GetAllAsync(expected), Times.Once);
    }

    [Theory]
    [InlineData("Unknown")]
    [InlineData("pending")]
    public async Task All_UnknownStatus_Throws400_AndDoesNotQuery(string status)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetAllAsync(status));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.True(error.Errors!.ContainsKey("status"));
        _claims.Verify(r => r.GetAllAsync(It.IsAny<string?>()), Times.Never);
    }

    [Fact]
    public async Task All_MapsTheOfficerView_WithClaimantAndReviewedAt()
    {
        _claims.Setup(r => r.GetAllAsync(null)).ReturnsAsync(new List<Claim> { ReviewedClaim() });

        var item = Assert.Single((await CreateService().GetAllAsync(null)).Items);

        Assert.Equal("Sara", item.Claimant!.FirstName);
        Assert.Equal("Haddad", item.Claimant.LastName);
        Assert.Equal("S1001", item.Claimant.StudentId);
        Assert.Equal(new DateTime(2026, 12, 21, 10, 0, 0), item.ReviewedAt);
        Assert.Equal(DateTimeKind.Utc, item.ReviewedAt!.Value.Kind);
        Assert.Equal("Reserved", item.ItemStatus);
    }

    [Fact]
    public async Task ById_Officer_GetsTheOfficerView()
    {
        _claims.Setup(r => r.GetByIdAsync(9)).ReturnsAsync(ReviewedClaim());

        var result = await CreateService().GetByIdAsync(9);

        Assert.Equal("S1001", result.Claimant!.StudentId);
        Assert.Equal("Initials inside.", result.ProofDetails);
    }

    [Fact]
    public async Task ById_OwnerStudent_GetsNoOfficerFields()
    {
        _currentUser.Setup(u => u.IsOfficer).Returns(false);
        _currentUser.Setup(u => u.IsStudent).Returns(true);
        _currentUser.Setup(u => u.UserId).Returns(12);
        _claims.Setup(r => r.GetByIdAsync(9)).ReturnsAsync(ReviewedClaim());

        var result = await CreateService().GetByIdAsync(9);

        Assert.Null(result.Claimant);
        Assert.Null(result.ReviewedAt);
    }
}
