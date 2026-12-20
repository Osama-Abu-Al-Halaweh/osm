using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-07 with mocked repositories: the service asks only for the caller's reports.
public class LostReportServiceMyReportsTests
{
    [Fact]
    public async Task ReturnsTheCallersReports_InTheRepositoryOrder()
    {
        var lostReports = new Mock<ILostReportRepository>();
        var currentUser = new Mock<ICurrentUser>();
        currentUser.Setup(u => u.UserId).Returns(7);
        lostReports.Setup(r => r.GetByOwnerAsync(7)).ReturnsAsync(new List<LostReport>
        {
            new() { LostReportId = 2, OwnerId = 7, ItemName = "New Phone", Status = LostReportStatus.Open },
            new() { LostReportId = 1, OwnerId = 7, ItemName = "Old Wallet", Status = LostReportStatus.Resolved }
        });
        var service = new LostReportService(lostReports.Object, Mock.Of<IUnitOfWork>(), currentUser.Object, TimeProvider.System);

        var result = await service.GetMyReportsAsync();

        Assert.Equal(new[] { 2, 1 }, result.Items.Select(i => i.Id));
        lostReports.Verify(r => r.GetByOwnerAsync(7), Times.Once);
    }
}
