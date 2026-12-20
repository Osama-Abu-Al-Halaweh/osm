using Laqeetha.Tests.Integration;
using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-10 rules with mocked repositories: only Open -> Resolved, and Resolved is final.
public class LostReportServiceResolveTests
{
    private readonly Mock<ILostReportRepository> _lostReports = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();
    private readonly LostReport _report = new() { LostReportId = 5, OwnerId = 7, Status = LostReportStatus.Open };

    public LostReportServiceResolveTests()
    {
        _lostReports.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(_report);
        _currentUser.Setup(u => u.UserId).Returns(7);
    }

    private LostReportService CreateService()
    {
        return new LostReportService(_lostReports.Object, _unitOfWork.Object, _currentUser.Object, new TestTimeProvider());
    }

    [Fact]
    public async Task Open_BecomesResolved_AndIsSaved()
    {
        var response = await CreateService().ResolveAsync(5);

        Assert.Equal(LostReportStatus.Resolved, _report.Status);
        Assert.Equal(LostReportStatus.Resolved, response.Status);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AlreadyResolved_Throws409_AndSavesNothing()
    {
        _report.Status = LostReportStatus.Resolved;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ResolveAsync(5));

        Assert.Equal(ErrorCodes.ReportResolved, error.Code);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
