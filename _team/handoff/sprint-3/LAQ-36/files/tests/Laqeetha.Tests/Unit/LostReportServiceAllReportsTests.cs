using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.Domain.Entities;
using Moq;

namespace Laqeetha.Tests.Unit;

// FR-11 with mocked repositories: the Officer list has the owner of every report.
public class LostReportServiceAllReportsTests
{
    [Fact]
    public async Task ReturnsEveryReport_WithItsOwner()
    {
        var lostReports = new Mock<ILostReportRepository>();
        lostReports.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<LostReport>
        {
            new() { LostReportId = 2, ItemName = "Keys", Owner = new User { FirstName = "Ali", LastName = "Omar", StudentId = "S1002" } },
            new() { LostReportId = 1, ItemName = "Wallet", Owner = new User { FirstName = "Sara", LastName = "Haddad", StudentId = "S1001" } }
        });
        var service = new LostReportService(lostReports.Object, Mock.Of<IUnitOfWork>(), Mock.Of<ICurrentUser>(), TimeProvider.System);

        var result = await service.GetAllAsync();

        Assert.Equal(new[] { 2, 1 }, result.Items.Select(i => i.Id));
        Assert.Equal(new[] { "S1002", "S1001" }, result.Items.Select(i => i.Owner!.StudentId));
    }
}
