using System.Net;
using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// US-05 acceptance criteria for access control, checked on the Lost Report endpoints with the FR-05 helper.
public class AccessAcceptanceTests : IntegrationTestBase
{
    public AccessAcceptanceTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // AC-1: an unauthenticated call to any protected API returns 401 (a JSON response, never a redirect).
    [Theory]
    [InlineData("GET", "/api/lost-reports/my")]
    [InlineData("GET", "/api/lost-reports")]
    [InlineData("GET", "/api/lost-reports/1")]
    [InlineData("POST", "/api/lost-reports")]
    [InlineData("PUT", "/api/lost-reports/1")]
    [InlineData("DELETE", "/api/lost-reports/1")]
    [InlineData("POST", "/api/lost-reports/1/resolve")]
    [InlineData("POST", "/api/auth/logout")]
    public async Task AC1_Unauthenticated_ProtectedApi_Gets401(string method, string url)
    {
        await AccessAssertions.AnonymousGets401Async(Factory, new HttpMethod(method), url);
    }

    // AC-2: a Student requesting another Student's Lost Report gets 403 and no report data.
    [Fact]
    public async Task AC2_Student_AnotherStudentsReport_Gets403_WithoutData()
    {
        var owner = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, owner.Id, "Private Diary");
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S1009");
        var otherClient = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, other.Email!, TestUsers.Password);

        var response = await otherClient.GetAsync($"/api/lost-reports/{report.LostReportId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var text = await response.Content.ReadAsStringAsync();
        Assert.Contains("FORBIDDEN", text);
        Assert.DoesNotContain("Private Diary", text);
        Assert.DoesNotContain("Library", text);
    }

    // AC-3: a Student calling an Officer-only operation gets 403 and nothing changes.
    [Fact]
    public async Task AC3_Student_OfficerOnlyOperation_Gets403_NothingChanges()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        await TestLostReports.CreateAsync(Factory, student.Id);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);

        await AccessAssertions.Gets403Async(client, HttpMethod.Get, "/api/lost-reports");

        Assert.Equal(1, await CountReportsAsync());
    }

    // AC-4: an Officer calling a Student-only operation gets 403 and nothing changes.
    [Fact]
    public async Task AC4_Officer_StudentOnlyOperations_Get403_NothingChanges()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var report = await TestLostReports.CreateAsync(Factory, student.Id);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var id = report.LostReportId;

        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, "/api/lost-reports");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, "/api/lost-reports/my");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Put, $"/api/lost-reports/{id}");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Delete, $"/api/lost-reports/{id}");
        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, $"/api/lost-reports/{id}/resolve");

        Assert.Equal(1, await CountReportsAsync());
        var saved = await TestLostReports.FindAsync(Factory, id);
        Assert.Equal(report.ItemName, saved!.ItemName);
        Assert.Equal(LostReportStatus.Open, saved.Status);
    }

    // A protected page while logged out redirects to the login page.
    [Theory]
    [InlineData("/FoundItems")]
    [InlineData("/FoundItems/Manage")]
    public async Task ProtectedPage_LoggedOut_RedirectsToLogin(string url)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    // A page of the wrong role shows the access denied page (403).
    [Fact]
    public async Task ProtectedPage_WrongRole_ShowsAccessDenied()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var redirect = await student.GetAsync("/FoundItems/Manage");
        var page = await student.GetAsync(redirect.Headers.Location);

        Assert.Equal(HttpStatusCode.Redirect, redirect.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, page.StatusCode);
        Assert.Contains("Access denied", await page.Content.ReadAsStringAsync());
    }

    private async Task<int> CountReportsAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.LostReports.CountAsync();
    }
}
