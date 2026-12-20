using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-08 rules with mocked repositories: 404, ownership 403, Officer view, 409 when Resolved.
public class LostReportServiceEditTests
{
    private readonly Mock<ILostReportRepository> _lostReports = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly LostReport _report = new()
    {
        LostReportId = 5,
        OwnerId = 7,
        ItemName = "Black Wallet",
        Description = "Leather wallet.",
        Location = "Library",
        DateLost = new DateOnly(2026, 12, 1),
        Status = LostReportStatus.Open,
        Owner = new User { FirstName = "Sara", LastName = "Haddad", StudentId = "S1001" }
    };

    public LostReportServiceEditTests()
    {
        _lostReports.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(_report);
    }

    private LostReportService CreateService(int userId, bool isOfficer = false)
    {
        _currentUser.Setup(u => u.UserId).Returns(userId);
        _currentUser.Setup(u => u.IsOfficer).Returns(isOfficer);
        _currentUser.Setup(u => u.IsStudent).Returns(!isOfficer);
        return new LostReportService(_lostReports.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    private static LostReportRequest ValidRequest()
    {
        return new LostReportRequest
        {
            ItemName = "Brown Wallet",
            Description = "Brown leather wallet.",
            Location = "Cafeteria",
            DateLost = new DateOnly(2026, 12, 2)
        };
    }

    [Fact]
    public async Task Get_Missing_Throws404()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(7).GetByIdAsync(99));

        Assert.Equal(ErrorCodes.NotFound, error.Code);
    }

    [Fact]
    public async Task Get_OtherStudent_Throws403()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(8).GetByIdAsync(5));

        Assert.Equal(ErrorCodes.Forbidden, error.Code);
    }

    [Fact]
    public async Task Get_Owner_HasNoOwnerField_Officer_HasTheOwner()
    {
        var ownerView = await CreateService(7).GetByIdAsync(5);
        var officerView = await CreateService(20, isOfficer: true).GetByIdAsync(5);

        Assert.Null(ownerView.Owner);
        Assert.Equal("S1001", officerView.Owner!.StudentId);
    }

    [Fact]
    public async Task Update_Owner_ChangesTheReport_AndSaves()
    {
        var response = await CreateService(7).UpdateAsync(5, ValidRequest());

        Assert.Equal("Brown Wallet", _report.ItemName);
        Assert.Equal("Brown Wallet", response.ItemName);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Update_Resolved_Throws409_AndSavesNothing()
    {
        _report.Status = LostReportStatus.Resolved;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(7).UpdateAsync(5, ValidRequest()));

        Assert.Equal(ErrorCodes.ReportResolved, error.Code);
        Assert.Equal("Black Wallet", _report.ItemName);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task Update_OtherStudent_Throws403_BeforeValidation()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService(8).UpdateAsync(5, new LostReportRequest()));

        Assert.Equal(ErrorCodes.Forbidden, error.Code);
    }
}
