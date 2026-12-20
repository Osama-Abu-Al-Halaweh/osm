using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// Sample unit test: a repository is replaced by a Moq mock, so no database is needed.
// Later sprints test the business services this way.
public class FoundItemRepositoryMockTests
{
    [Fact]
    public async Task MockedRepository_ReturnsTheConfiguredItem()
    {
        var item = new FoundItem
        {
            FoundItemId = 7,
            ItemName = "Black Backpack",
            Description = "Black backpack with a laptop sleeve.",
            Location = "Library",
            DateFound = new DateOnly(2026, 12, 1)
        };

        var repository = new Mock<IFoundItemRepository>();
        repository.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(item);

        var result = await repository.Object.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal("Black Backpack", result.ItemName);
        Assert.Equal(FoundItemStatus.Available, result.Status);
        repository.Verify(r => r.GetByIdAsync(7), Times.Once);
    }

    [Fact]
    public async Task MockedRepository_ReturnsNullForUnknownId()
    {
        var repository = new Mock<IFoundItemRepository>();

        var result = await repository.Object.GetByIdAsync(999);

        Assert.Null(result);
    }
}
