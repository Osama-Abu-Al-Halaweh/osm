using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-15 rules with mocked repositories: Students see Available only, filters are passed on, dates are checked.
public class FoundItemServiceSearchTests
{
    private readonly Mock<IFoundItemRepository> _foundItems = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private FoundItemService CreateService(bool isOfficer)
    {
        _currentUser.Setup(u => u.IsOfficer).Returns(isOfficer);
        _currentUser.Setup(u => u.IsStudent).Returns(!isOfficer);
        _foundItems
            .Setup(r => r.SearchAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>()))
            .ReturnsAsync(new List<FoundItem> { Item(1, FoundItemStatus.Available) });
        return new FoundItemService(_foundItems.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    private static FoundItem Item(int id, string status)
    {
        return new FoundItem
        {
            FoundItemId = id,
            ItemName = "Black Wallet",
            Description = "Leather wallet.",
            Location = "Library",
            DateFound = new DateOnly(2026, 12, 1),
            Status = status
        };
    }

    [Fact]
    public async Task Student_SearchesAvailableOnly_AndGetsTheStudentView()
    {
        var result = await CreateService(isOfficer: false).SearchAsync(new FoundItemSearchRequest { Keyword = " wallet " });

        _foundItems.Verify(r => r.SearchAsync(FoundItemStatus.Available, "wallet", null, null, null), Times.Once);
        Assert.Null(result.Items.Single().CreatedAt);
    }

    [Fact]
    public async Task Officer_SearchesEveryStatus_WithAllFilters_AndGetsCreatedAt()
    {
        var request = new FoundItemSearchRequest
        {
            Keyword = "phone",
            Location = "Library",
            DateFrom = "2026-12-01",
            DateTo = "2026-12-05"
        };

        var result = await CreateService(isOfficer: true).SearchAsync(request);

        _foundItems.Verify(r => r.SearchAsync(null, "phone", "Library",
            new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5)), Times.Once);
        Assert.NotNull(result.Items.Single().CreatedAt);
    }

    [Fact]
    public async Task DateFromAfterDateTo_Throws400_OnDateTo()
    {
        var request = new FoundItemSearchRequest { DateFrom = "2026-12-05", DateTo = "2026-12-01" };

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(isOfficer: true).SearchAsync(request));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.True(error.Errors!.ContainsKey("dateTo"));
    }

    [Fact]
    public async Task InvalidDate_Throws400_OnThatField()
    {
        var request = new FoundItemSearchRequest { DateFrom = "01/12/2026" };

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(isOfficer: false).SearchAsync(request));

        Assert.True(error.Errors!.ContainsKey("dateFrom"));
    }

    [Fact]
    public async Task GetById_Student_ReservedItem_Throws404()
    {
        var service = CreateService(isOfficer: false);
        _foundItems.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(Item(4, FoundItemStatus.Reserved));

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => service.GetByIdAsync(4));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }

    [Fact]
    public async Task GetById_Officer_ReservedItem_IsReturned()
    {
        var service = CreateService(isOfficer: true);
        _foundItems.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(Item(4, FoundItemStatus.Reserved));

        var response = await service.GetByIdAsync(4);

        Assert.Equal("Reserved", response.Status);
    }

    [Fact]
    public async Task GetById_Missing_Throws404()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(isOfficer: true).GetByIdAsync(99));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }
}
