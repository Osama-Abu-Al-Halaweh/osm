using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-10 / EP-11: POST /api/lost-reports/{id}/resolve.
public class ResolveLostReportTests : IntegrationTestBase
{
    public ResolveLostReportTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int id) => $"/api/lost-reports/{id}";

    private static string ResolveUrl(int id) => $"/api/lost-reports/{id}/resolve";

    private async Task<(LostReport Report, HttpClient OwnerClient)> CreateOwnedReportAsync()
    {
        var owner = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, owner.Id);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, owner.Email!, TestUsers.Password);
        return (report, client);
    }

    [Fact]
    public async Task Owner_OpenReport_Gets200_StatusResolved()
    {
        var (report, client) = await CreateOwnedReportAsync();

        var response = await AntiforgeryHelper.PostJsonAsync(client, ResolveUrl(report.LostReportId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Resolved", body.GetProperty("status").GetString());
        Assert.Equal(LostReportStatus.Resolved, (await TestLostReports.FindAsync(Factory, report.LostReportId))!.Status);
    }

    [Fact]
    public async Task ResolveAgain_Gets409()
    {
        var (report, client) = await CreateOwnedReportAsync();
        await AntiforgeryHelper.PostJsonAsync(client, ResolveUrl(report.LostReportId));

        var response = await AntiforgeryHelper.PostJsonAsync(client, ResolveUrl(report.LostReportId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("REPORT_RESOLVED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // Resolved is final: edit (EP-09) and delete (EP-10) return 409 and nothing changes.
    [Fact]
    public async Task AfterResolved_EditAndDelete_Get409_AndNothingChanges()
    {
        var (report, client) = await CreateOwnedReportAsync();
        await AntiforgeryHelper.PostJsonAsync(client, ResolveUrl(report.LostReportId));

        var edit = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(report.LostReportId), new
        {
            itemName = "Changed Name",
            description = "Changed description.",
            location = "Gym",
            dateLost = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        });
        var delete = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.Conflict, edit.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        var saved = await TestLostReports.FindAsync(Factory, report.LostReportId);
        Assert.NotNull(saved);
        Assert.Equal(report.ItemName, saved.ItemName);
        Assert.Equal(LostReportStatus.Resolved, saved.Status);
    }

    [Fact]
    public async Task OtherStudent_Gets403_AndTheReportStaysOpen()
    {
        var (report, _) = await CreateOwnedReportAsync();
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S1009");
        var otherClient = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, other.Email!, TestUsers.Password);

        await AccessAssertions.Gets403Async(otherClient, HttpMethod.Post, ResolveUrl(report.LostReportId));

        Assert.Equal(LostReportStatus.Open, (await TestLostReports.FindAsync(Factory, report.LostReportId))!.Status);
    }

    [Fact]
    public async Task Officer_Gets403()
    {
        var (report, _) = await CreateOwnedReportAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, ResolveUrl(report.LostReportId));
    }

    [Fact]
    public async Task Missing_Gets404()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, ResolveUrl(999999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, ResolveUrl(1));
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var (report, client) = await CreateOwnedReportAsync();

        var response = await client.PostAsync(ResolveUrl(report.LostReportId), null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
