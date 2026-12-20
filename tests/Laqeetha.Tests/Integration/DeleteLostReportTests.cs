using System.Net;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-09 / EP-10: DELETE /api/lost-reports/{id}.
public class DeleteLostReportTests : IntegrationTestBase
{
    public DeleteLostReportTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int id) => $"/api/lost-reports/{id}";

    private async Task<(LostReport Report, HttpClient OwnerClient)> CreateOwnedReportAsync(string status = LostReportStatus.Open)
    {
        var owner = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, owner.Id, status: status);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, owner.Email!, TestUsers.Password);
        return (report, client);
    }

    [Fact]
    public async Task Owner_OpenReport_Gets204_AndTheReportIsDeleted()
    {
        var (report, client) = await CreateOwnedReportAsync();

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await TestLostReports.FindAsync(Factory, report.LostReportId));
    }

    [Fact]
    public async Task Missing_Gets404()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, Url(999999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task Resolved_Gets409_AndTheReportRemains()
    {
        var (report, client) = await CreateOwnedReportAsync(LostReportStatus.Resolved);

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("REPORT_RESOLVED", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestLostReports.FindAsync(Factory, report.LostReportId));
    }

    [Fact]
    public async Task OtherStudent_Gets403_AndTheReportRemains()
    {
        var (report, _) = await CreateOwnedReportAsync();
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S1009");
        var otherClient = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, other.Email!, TestUsers.Password);

        await AccessAssertions.Gets403Async(otherClient, HttpMethod.Delete, Url(report.LostReportId));

        Assert.NotNull(await TestLostReports.FindAsync(Factory, report.LostReportId));
    }

    [Fact]
    public async Task Officer_Gets403_AndTheReportRemains()
    {
        var (report, _) = await CreateOwnedReportAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Delete, Url(report.LostReportId));

        Assert.NotNull(await TestLostReports.FindAsync(Factory, report.LostReportId));
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Delete, Url(1));
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var (report, client) = await CreateOwnedReportAsync();

        var response = await client.DeleteAsync(Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestLostReports.FindAsync(Factory, report.LostReportId));
    }
}
