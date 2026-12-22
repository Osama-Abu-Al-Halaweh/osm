using System.Text.Json;
using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-12 rules with mocked repositories: status Available, validation, and the Student view shape (BR-08).
public class FoundItemServiceCreateTests
{
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly TestTimeProvider _clock = new();

    public FoundItemServiceCreateTests()
    {
        _currentUser.Setup(u => u.IsOfficer).Returns(true);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero));
    }

    private FoundItemService CreateService()
    {
        return new FoundItemService(_foundItems.Object, _unitOfWork.Object, _currentUser.Object, _clock);
    }

    private static FoundItemRequest ValidRequest()
    {
        return new FoundItemRequest
        {
            ItemName = "  Grey Laptop Bag  ",
            Description = "Grey laptop bag.",
            Location = "Engineering Building",
            DateFound = new DateOnly(2026, 12, 21)
        };
    }

    [Fact]
    public async Task Valid_AddsAnAvailableItem_AndSavesOnce()
    {
        FoundItem? added = null;
        _foundItems.Setup(r => r.Add(It.IsAny<FoundItem>())).Callback<FoundItem>(f => added = f);

        var response = await CreateService().CreateAsync(ValidRequest());

        Assert.NotNull(added);
        Assert.Equal(FoundItemStatus.Available, added.Status);
        Assert.Equal("Grey Laptop Bag", added.ItemName);                     // trimmed
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, added.CreatedAt);
        Assert.Equal("Available", response.Status);
        Assert.Equal(DateTimeKind.Utc, response.CreatedAt!.Value.Kind);     // Officer view has createdAt
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task EmptyFields_ReturnsOneErrorPerField_AndSavesNothing()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService().CreateAsync(new FoundItemRequest { ItemName = " " }));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Equal(new[] { "dateFound", "description", "itemName", "location" }, error.Errors!.Keys.Order());
        _foundItems.Verify(r => r.Add(It.IsAny<FoundItem>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task FutureDateFound_UsesTheCampusDate()
    {
        // 22:30 UTC on 21 December is already 22 December in Hebron (UTC+2):
        // 22 December is "today" on campus (allowed) and 23 December is in the future.
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 22, 30, 0, TimeSpan.Zero));
        var today = ValidRequest();
        today.DateFound = new DateOnly(2026, 12, 22);
        var future = ValidRequest();
        future.DateFound = new DateOnly(2026, 12, 23);

        await CreateService().CreateAsync(today);
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().CreateAsync(future));

        Assert.True(error.Errors!.ContainsKey("dateFound"));
    }

    // BR-08 / US-12 AC-3: the Student view has exactly id, itemName, description, location, dateFound and status.
    [Fact]
    public void StudentView_HasOnlyTheFourFieldsTheIdAndTheStatus()
    {
        var studentView = new FoundItemResponse
        {
            Id = 3,
            ItemName = "Grey Laptop Bag",
            Description = "Grey laptop bag.",
            Location = "Library",
            DateFound = new DateOnly(2026, 12, 1),
            Status = "Available"
        };

        var json = JsonSerializer.SerializeToElement(studentView, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        var names = json.EnumerateObject().Select(p => p.Name).Order();
        Assert.Equal(new[] { "dateFound", "description", "id", "itemName", "location", "status" }, names);
    }
}
