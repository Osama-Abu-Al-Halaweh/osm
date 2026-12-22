using System.Net;

namespace Laqeetha.Tests.Integration;

// The Lost Report page shells (PG-06, PG-07, PG-15): the role requirement and the page content.
// The rules behind the pages (validation, ownership, Resolved is final) are tested on the API.
public class LostReportPagesTests : IntegrationTestBase
{
    public LostReportPagesTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // ---------- Role requirement ----------

    [Theory]
    [InlineData("/LostReports/Create")]
    [InlineData("/LostReports/My")]
    [InlineData("/LostReports/Edit/1")]
    public async Task StudentPage_Anonymous_RedirectsToLogin(string url)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Theory]
    [InlineData("/LostReports/Create")]
    [InlineData("/LostReports/My")]
    [InlineData("/LostReports/Edit/1")]
    public async Task StudentPage_Officer_RedirectsToAccessDenied(string url)
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }

    // ---------- PG-07 Create (US-06) ----------

    [Fact]
    public async Task Create_Student_SeesTheFormWithAnErrorPlaceForEveryField()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/LostReports/Create");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"lost-report-form\"", html);
        foreach (var field in new[] { "itemName", "description", "location", "dateLost" })
        {
            Assert.Contains($"name=\"{field}\"", html);
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("type=\"date\"", html);
        Assert.Contains("src=\"/js/lost-report-form.js", html);
    }

    // ---------- PG-06 My Lost Reports (US-07) ----------

    [Fact]
    public async Task My_Student_SeesTheListWithAnEmptyStateAndACreateLink()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/LostReports/My");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"reports-table\"", html);
        Assert.Contains("<th>Status</th>", html);
        Assert.Contains("id=\"empty-state\"", html);
        Assert.Contains("href=\"/LostReports/Create\"", html);
        Assert.Contains("src=\"/js/my-lost-reports.js", html);
    }

    // ---------- PG-07 Edit (US-08) ----------

    [Fact]
    public async Task Edit_Student_SeesTheSameFormWithTheReportId()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/LostReports/Edit/42");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"lost-report-form\"", html);
        Assert.Contains("data-report-id=\"42\"", html);
        foreach (var field in new[] { "itemName", "description", "location", "dateLost" })
        {
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("src=\"/js/lost-report-form.js", html);
    }

    // ---------- PG-08 Delete action on PG-06 (US-09) ----------

    // The My Lost Reports script asks for a confirmation before it calls EP-10.
    [Fact]
    public async Task My_Script_ConfirmsBeforeDeleting()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var script = await client.GetStringAsync("/js/my-lost-reports.js");

        Assert.Contains("window.confirm(", script);
        Assert.Contains("api.delete(\"/api/lost-reports/\"", script);
    }

    // ---------- PG-08 Resolve action on PG-06 (US-10) ----------

    // The My Lost Reports script confirms before calling EP-11 and offers the controls for Open reports only.
    [Fact]
    public async Task My_Script_ConfirmsBeforeResolving_AndOffersControlsForOpenReportsOnly()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var script = await client.GetStringAsync("/js/my-lost-reports.js");

        Assert.Contains("\"/resolve\"", script);
        Assert.Contains("if (report.status === \"Open\")", script);
    }

    // ---------- PG-15 Officer Lost Reports (US-11) ----------

    [Fact]
    public async Task All_Officer_SeesTheTableWithOwnersAndStatuses_AndADetailsPanel()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/LostReports/All");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"all-reports-table\"", html);
        Assert.Contains("<th>Owner</th>", html);
        Assert.Contains("<th>Status</th>", html);
        Assert.Contains("id=\"report-details\"", html);
        Assert.Contains("src=\"/js/officer-lost-reports.js", html);
    }

    // AC-2: the page offers no edit, delete or resolve actions, and its script only reads (GET).
    [Fact]
    public async Task All_HasNoEditDeleteOrResolveActions()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var html = await officer.GetStringAsync("/LostReports/All");
        var script = await officer.GetStringAsync("/js/officer-lost-reports.js");

        Assert.DoesNotContain("/LostReports/Edit", html);
        Assert.DoesNotContain("/LostReports/Edit", script);
        Assert.DoesNotContain("api.put", script);
        Assert.DoesNotContain("api.delete", script);
        Assert.DoesNotContain("api.post", script);
    }

    [Fact]
    public async Task All_Anonymous_RedirectsToLogin()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/LostReports/All");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task All_Student_RedirectsToAccessDenied()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/LostReports/All");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
