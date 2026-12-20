using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-11 / EP-07: GET /api/lost-reports (Officer read-only view of all reports).
public class OfficerLostReportsTests : IntegrationTestBase
{
    private const string Url = "/api/lost-reports";

    public OfficerLostReportsTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Officer_SeesAllReports_WithOwner_NewestFirst()
    {
        var sara = await TestUsers.CreateStudentAsync(Factory);
        var ali = await TestUsers.CreateStudentAsync(Factory, "ali@test.ppu.edu", "S1002");
        await TestLostReports.CreateAsync(Factory, sara.Id, "Old Wallet", createdAt: DateTime.UtcNow.AddDays(-2));
        await TestLostReports.CreateAsync(Factory, ali.Id, "Ali Keys", LostReportStatus.Resolved, DateTime.UtcNow.AddDays(-1));
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        Assert.Equal(2, items.GetArrayLength());
        Assert.Equal("Ali Keys", items[0].GetProperty("itemName").GetString());
        Assert.Equal("S1002", items[0].GetProperty("owner").GetProperty("studentId").GetString());
        Assert.Equal("Old Wallet", items[1].GetProperty("itemName").GetString());
        Assert.Equal("Sara", items[1].GetProperty("owner").GetProperty("firstName").GetString());
    }

    [Fact]
    public async Task Officer_NoReports_GetsAnEmptyList()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var items = (await officer.GetFromJsonAsync<JsonElement>(Url)).GetProperty("items");

        Assert.Equal(0, items.GetArrayLength());
    }

    [Fact]
    public async Task Student_Gets403()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Get, Url);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, Url);
    }

    // Read-only: an Officer gets 403 on EP-09 (edit), EP-10 (delete) and EP-11 (resolve), and nothing changes.
    [Fact]
    public async Task Officer_WriteAttempts_Get403_AndNothingChanges()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, student.Id);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var id = report.LostReportId;

        await AccessAssertions.Gets403Async(officer, HttpMethod.Put, $"{Url}/{id}");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Delete, $"{Url}/{id}");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, $"{Url}/{id}/resolve");

        var saved = await TestLostReports.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal(report.ItemName, saved.ItemName);
        Assert.Equal(LostReportStatus.Open, saved.Status);
    }
}
