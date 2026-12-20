using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-08 / EP-08 GET /api/lost-reports/{id} and EP-09 PUT /api/lost-reports/{id}.
public class EditLostReportTests : IntegrationTestBase
{
    public EditLostReportTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int id) => $"/api/lost-reports/{id}";

    private object ValidBody(string itemName = "Red Umbrella")
    {
        return new
        {
            itemName,
            description = "Red umbrella with a black handle.",
            location = "Cafeteria",
            dateLost = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        };
    }

    private async Task<(User Owner, LostReport Report, HttpClient OwnerClient)> CreateOwnedReportAsync(
        string status = LostReportStatus.Open)
    {
        var owner = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, owner.Id, status: status);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, owner.Email!, TestUsers.Password);
        return (owner, report, client);
    }

    private async Task<HttpClient> LoginAsOtherStudentAsync()
    {
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S1009");
        return await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, other.Email!, TestUsers.Password);
    }

    // ---------- EP-08 GET ----------

    [Fact]
    public async Task Get_Owner_Gets200_WithoutOwnerField()
    {
        var (_, report, client) = await CreateOwnedReportAsync();

        var response = await client.GetAsync(Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(report.LostReportId, body.GetProperty("id").GetInt32());
        Assert.False(body.TryGetProperty("owner", out _));
    }

    [Fact]
    public async Task Get_Officer_Gets200_WithTheOwner()
    {
        var (owner, report, _) = await CreateOwnedReportAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync(Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ownerJson = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("owner");
        Assert.Equal(owner.FirstName, ownerJson.GetProperty("firstName").GetString());
        Assert.Equal(owner.LastName, ownerJson.GetProperty("lastName").GetString());
        Assert.Equal(owner.StudentId, ownerJson.GetProperty("studentId").GetString());
    }

    [Fact]
    public async Task Get_OtherStudent_Gets403_WithoutData()
    {
        var (_, report, _) = await CreateOwnedReportAsync();
        var other = await LoginAsOtherStudentAsync();

        var response = await other.GetAsync(Url(report.LostReportId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var text = await response.Content.ReadAsStringAsync();
        Assert.Contains("FORBIDDEN", text);
        Assert.DoesNotContain(report.ItemName, text);
    }

    [Fact]
    public async Task Get_Missing_Gets404()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await client.GetAsync(Url(999999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task Get_Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, Url(1));
    }

    // ---------- EP-09 PUT ----------

    [Fact]
    public async Task Put_Owner_Gets200_AndTheReportIsUpdated()
    {
        var (_, report, client) = await CreateOwnedReportAsync();

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(report.LostReportId), ValidBody());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Red Umbrella", body.GetProperty("itemName").GetString());
        Assert.Equal("Open", body.GetProperty("status").GetString());
        var saved = await TestLostReports.FindAsync(Factory, report.LostReportId);
        Assert.Equal("Red Umbrella", saved!.ItemName);
        Assert.Equal("Cafeteria", saved.Location);
    }

    [Fact]
    public async Task Put_Missing_Gets404()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(999999), ValidBody());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_OtherStudent_Gets403_AndNothingChanges()
    {
        var (_, report, _) = await CreateOwnedReportAsync();
        var other = await LoginAsOtherStudentAsync();

        var response = await AntiforgeryHelper.SendJsonAsync(other, HttpMethod.Put, Url(report.LostReportId), ValidBody());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(report.ItemName, (await TestLostReports.FindAsync(Factory, report.LostReportId))!.ItemName);
    }

    [Fact]
    public async Task Put_Officer_Gets403()
    {
        var (_, report, _) = await CreateOwnedReportAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Put, Url(report.LostReportId));
    }

    [Fact]
    public async Task Put_InvalidBody_Gets400()
    {
        var (_, report, client) = await CreateOwnedReportAsync();

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(report.LostReportId), ValidBody(itemName: " "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("itemName"));
    }

    [Fact]
    public async Task Put_Resolved_Gets409_AndNothingChanges()
    {
        var (_, report, client) = await CreateOwnedReportAsync(LostReportStatus.Resolved);

        var response = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(report.LostReportId), ValidBody());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("REPORT_RESOLVED", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Equal(report.ItemName, (await TestLostReports.FindAsync(Factory, report.LostReportId))!.ItemName);
    }

    [Fact]
    public async Task Put_Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Put, Url(1));
    }

    [Fact]
    public async Task Put_WithoutAntiforgeryToken_Gets400()
    {
        var (_, report, client) = await CreateOwnedReportAsync();

        var response = await client.PutAsJsonAsync(Url(report.LostReportId), ValidBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // Check order (API-D2): 404 -> ownership 403 -> validation 400 -> business rule 409.
    [Fact]
    public async Task Put_CheckOrder_IsFollowed()
    {
        var (owner, report, client) = await CreateOwnedReportAsync();
        var resolved = await TestLostReports.CreateAsync(Factory, owner.Id, "Resolved Item", LostReportStatus.Resolved);
        var other = await LoginAsOtherStudentAsync();
        var invalid = ValidBody(itemName: "");

        var missing = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(999999), invalid);
        var notOwner = await AntiforgeryHelper.SendJsonAsync(other, HttpMethod.Put, Url(report.LostReportId), invalid);
        var invalidOnResolved = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, Url(resolved.LostReportId), invalid);

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notOwner.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidOnResolved.StatusCode);
    }
}
