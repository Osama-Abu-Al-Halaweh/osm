using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-14 rules with mocked repositories: Available AND no claims; ITEM_NOT_AVAILABLE is checked first.
public class FoundItemServiceDeleteTests
{
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly FoundItem _item = new()
    {
        FoundItemId = 5,
        ItemName = "Black Wallet",
        Description = "Leather wallet.",
        Location = "Library",
        DateFound = new DateOnly(2026, 12, 1),
        Status = FoundItemStatus.Available
    };

    public FoundItemServiceDeleteTests()
    {
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _foundItems.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(_item);
    }

    private FoundItemService CreateService()
    {
        return new FoundItemService(_foundItems.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    [Fact]
    public async Task AvailableWithoutClaims_RemovesTheItem_AndSaves()
    {
        _foundItems.Setup(r => r.HasClaimsAsync(5)).ReturnsAsync(false);

        await CreateService().DeleteAsync(5);

        _foundItems.Verify(r => r.Remove(_item), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task WithClaims_Throws409HasClaims_AndRemovesNothing()
    {
        _foundItems.Setup(r => r.HasClaimsAsync(5)).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().DeleteAsync(5));

        Assert.Equal(ErrorCodes.ItemHasClaims, error.Code);
        _foundItems.Verify(r => r.Remove(It.IsAny<FoundItem>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task NotAvailable_Throws409NotAvailable_BeforeCheckingClaims()
    {
        _item.Status = FoundItemStatus.Reserved;
        _foundItems.Setup(r => r.HasClaimsAsync(5)).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().DeleteAsync(5));

        Assert.Equal(ErrorCodes.ItemNotAvailable, error.Code);
        _foundItems.Verify(r => r.HasClaimsAsync(It.IsAny<int>()), Times.Never);
        _foundItems.Verify(r => r.Remove(It.IsAny<FoundItem>()), Times.Never);
    }

    [Fact]
    public async Task Missing_Throws404()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().DeleteAsync(99));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }
}
