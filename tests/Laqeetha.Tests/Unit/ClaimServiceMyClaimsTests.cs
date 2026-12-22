using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-17 rules with mocked repositories: own claims only; 404 -> 403 for another Student; Officers read any claim.
public class ClaimServiceMyClaimsTests
{
    private readonly Mock<IClaimRepository> _claims = new();
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    public ClaimServiceMyClaimsTests()
    {
        _currentUser.Setup(u => u.UserId).Returns(12);
        _currentUser.Setup(u => u.IsStudent).Returns(true);
    }

    private ClaimService CreateService()
    {
        return new ClaimService(_claims.Object, _foundItems.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider(),
            new Mock<INotificationRepository>().Object, new Mock<INotificationFactory>().Object);
    }

    private static Claim NewClaim(int claimId, int claimantId, string itemStatus = FoundItemStatus.Available)
    {
        return new Claim
        {
            ClaimId = claimId,
            FoundItemId = 5,
            ClaimantId = claimantId,
            ProofDetails = "Initials inside.",
            Status = ClaimStatus.Pending,
            CreatedAt = new DateTime(2026, 12, 20, 8, 0, 0),
            FoundItem = new FoundItem { FoundItemId = 5, ItemName = "Black Wallet", Status = itemStatus },
            Claimant = new User { Id = claimantId, FirstName = "Sara", LastName = "Haddad", StudentId = "S1001" }
        };
    }

    [Fact]
    public async Task My_AsksTheRepositoryForTheCallersClaims_AndMapsThem()
    {
        _claims.Setup(r => r.GetByClaimantAsync(12))
            .ReturnsAsync(new List<Claim> { NewClaim(2, 12, FoundItemStatus.Reserved), NewClaim(1, 12) });

        var result = await CreateService().GetMyClaimsAsync();

        Assert.Equal(new[] { 2, 1 }, result.Items.Select(c => c.Id));
        Assert.Equal("Black Wallet", result.Items[0].ItemName);
        Assert.Equal("Reserved", result.Items[0].ItemStatus);
        Assert.Equal("Pending", result.Items[0].ClaimStatus);
        Assert.Equal(DateTimeKind.Utc, result.Items[0].CreatedAt.Kind);
        _claims.Verify(r => r.GetByClaimantAsync(12), Times.Once);
    }

    [Fact]
    public async Task ById_Missing_Throws404()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetByIdAsync(99));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }

    [Fact]
    public async Task ById_AnotherStudentsClaim_Throws403()
    {
        _claims.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(NewClaim(7, claimantId: 30));

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetByIdAsync(7));

        Assert.Equal(ErrorCodes.Forbidden, error.Code);
    }

    [Fact]
    public async Task ById_Owner_GetsTheClaim()
    {
        _claims.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(NewClaim(7, claimantId: 12));

        var result = await CreateService().GetByIdAsync(7);

        Assert.Equal(7, result.Id);
        Assert.Equal("Initials inside.", result.ProofDetails);
    }

    [Fact]
    public async Task ById_Officer_GetsAnyClaim()
    {
        _currentUser.Setup(u => u.IsStudent).Returns(false);
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _claims.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(NewClaim(7, claimantId: 30));

        var result = await CreateService().GetByIdAsync(7);

        Assert.Equal(7, result.Id);
    }
}
