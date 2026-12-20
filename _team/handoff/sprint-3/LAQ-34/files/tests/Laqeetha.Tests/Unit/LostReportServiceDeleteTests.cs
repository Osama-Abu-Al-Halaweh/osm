using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-09 rules with mocked repositories: only the owner deletes, only while Open.
public class LostReportServiceDeleteTests
{
    private readonly Mock<ILostReportRepository> _lostReports = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly LostReport _report = new() { LostReportId = 5, OwnerId = 7, Status = LostReportStatus.Open };

    public LostReportServiceDeleteTests()
    {
        _lostReports.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(_report);
    }

    private LostReportService CreateService(int userId)
    {
        _currentUser.Setup(u => u.UserId).Returns(userId);
        return new LostReportService(_lostReports.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    [Fact]
    public async Task Owner_OpenReport_IsRemovedAndSaved()
    {
        await CreateService(7).DeleteAsync(5);

        _lostReports.Verify(r => r.Remove(_report), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Resolved_Throws409_AndRemovesNothing()
    {
        _report.Status = LostReportStatus.Resolved;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(7).DeleteAsync(5));

        Assert.Equal(ErrorCodes.ReportResolved, error.Code);
        _lostReports.Verify(r => r.Remove(It.IsAny<LostReport>()), Times.Never);
    }

    [Fact]
    public async Task OtherStudent_Throws403_AndRemovesNothing()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService(8).DeleteAsync(5));

        Assert.Equal(ErrorCodes.Forbidden, error.Code);
        _lostReports.Verify(r => r.Remove(It.IsAny<LostReport>()), Times.Never);
    }
}
