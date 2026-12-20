using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-06 rules with mocked repositories: owner from ICurrentUser, status Open, BR-05 validation.
public class LostReportServiceCreateTests
{
    private readonly Mock<ILostReportRepository> _lostReports = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly TestTimeProvider _clock = new();

    public LostReportServiceCreateTests()
    {
        _currentUser.Setup(u => u.UserId).Returns(7);
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 10, 0, 0, TimeSpan.Zero));
    }

    private LostReportService CreateService()
    {
        return new LostReportService(_lostReports.Object, _unitOfWork.Object, _currentUser.Object, _clock);
    }

    private static LostReportRequest ValidRequest()
    {
        return new LostReportRequest
        {
            ItemName = "  Blue Umbrella  ",
            Description = "Blue umbrella with a wooden handle.",
            Location = "Library",
            DateLost = new DateOnly(2026, 12, 20)
        };
    }

    [Fact]
    public async Task Valid_AddsAnOpenReportOwnedByTheCaller_AndSavesOnce()
    {
        LostReport? added = null;
        _lostReports.Setup(r => r.Add(It.IsAny<LostReport>())).Callback<LostReport>(r => added = r);

        var response = await CreateService().CreateAsync(ValidRequest());

        Assert.NotNull(added);
        Assert.Equal(7, added.OwnerId);
        Assert.Equal(LostReportStatus.Open, added.Status);
        Assert.Equal("Blue Umbrella", added.ItemName);                       // trimmed
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, added.CreatedAt);      // UTC timestamp from the clock
        Assert.Equal(DateTimeKind.Utc, response.CreatedAt.Kind);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task EmptyFields_ReturnsOneErrorPerField_AndSavesNothing()
    {
        var request = new LostReportRequest { ItemName = "   ", Description = "", Location = null, DateLost = null };

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().CreateAsync(request));

        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Equal(new[] { "itemName", "description", "location", "dateLost" }, error.Errors!.Keys);
        _lostReports.Verify(r => r.Add(It.IsAny<LostReport>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task TooLongText_ReturnsTheFieldError()
    {
        var request = ValidRequest();
        request.ItemName = new string('a', 101);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().CreateAsync(request));

        Assert.Equal(new[] { "itemName" }, error.Errors!.Keys);
    }

    [Fact]
    public async Task FutureDate_ReturnsTheDateError()
    {
        var request = ValidRequest();
        request.DateLost = new DateOnly(2026, 12, 22);   // tomorrow on campus

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().CreateAsync(request));

        Assert.Equal(new[] { "dateLost" }, error.Errors!.Keys);
    }

    // At 23:30 UTC on 21 December it is already 22 December in Hebron, so 22 December is "today", not the future.
    [Fact]
    public async Task At2330Utc_TheCampusDateIsAccepted()
    {
        _clock.SetUtcNow(new DateTimeOffset(2026, 12, 21, 23, 30, 0, TimeSpan.Zero));
        var request = ValidRequest();
        request.DateLost = new DateOnly(2026, 12, 22);

        var response = await CreateService().CreateAsync(request);

        Assert.Equal(new DateOnly(2026, 12, 22), response.DateLost);
    }
}
