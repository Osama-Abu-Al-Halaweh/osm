using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-13 rules with mocked repositories: 404, 400, 409 ITEM_NOT_AVAILABLE and the conditional update.
public class FoundItemServiceEditTests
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

    public FoundItemServiceEditTests()
    {
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _foundItems.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(_item);
        _foundItems
            .Setup(r => r.UpdateIfAvailableAsync(5, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateOnly>()))
            .ReturnsAsync(true);
    }

    private FoundItemService CreateService()
    {
        return new FoundItemService(_foundItems.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    private static FoundItemRequest ValidRequest()
    {
        return new FoundItemRequest
        {
            ItemName = " Brown Wallet ",
            Description = "Brown leather wallet.",
            Location = "Cafeteria",
            DateFound = new DateOnly(2026, 12, 2)
        };
    }

    [Fact]
    public async Task Available_UsesTheConditionalUpdate_WithTrimmedValues()
    {
        var response = await CreateService().UpdateAsync(5, ValidRequest());

        _foundItems.Verify(r => r.UpdateIfAvailableAsync(5, "Brown Wallet", "Brown leather wallet.", "Cafeteria",
            new DateOnly(2026, 12, 2)), Times.Once);
        Assert.Equal("Brown Wallet", response.ItemName);
        Assert.Equal("Available", response.Status);
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task NotAvailable_Throws409_AndDoesNotUpdate(string status)
    {
        _item.Status = status;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().UpdateAsync(5, ValidRequest()));

        Assert.Equal(ErrorCodes.ItemNotAvailable, error.Code);
        _foundItems.Verify(r => r.UpdateIfAvailableAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string>(), It.IsAny<DateOnly>()), Times.Never);
    }

    // The status changed between the check and the update: no row is updated -> 409.
    [Fact]
    public async Task ConditionalUpdateChangesNoRow_Throws409()
    {
        _foundItems
            .Setup(r => r.UpdateIfAvailableAsync(5, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateOnly>()))
            .ReturnsAsync(false);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().UpdateAsync(5, ValidRequest()));

        Assert.Equal(ErrorCodes.ItemNotAvailable, error.Code);
    }

    [Fact]
    public async Task Missing_Throws404()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().UpdateAsync(99, ValidRequest()));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }

    [Fact]
    public async Task Invalid_Throws400_BeforeTheStatusCheck()
    {
        _item.Status = FoundItemStatus.Reserved;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService().UpdateAsync(5, new FoundItemRequest()));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
    }
}
