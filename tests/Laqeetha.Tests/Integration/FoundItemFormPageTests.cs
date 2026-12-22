using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-11: the Found Item form pages (register US-12, edit US-13). Security Officers only.
// The rules behind the form (validation, status Available) are tested on the API.
public class FoundItemFormPageTests : IntegrationTestBase
{
    private const string DescriptionHint = "Enter a general description without distinguishing features";

    public FoundItemFormPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Theory]
    [InlineData("/FoundItems/Create")]
    [InlineData("/FoundItems/Edit/1")]
    public async Task Page_Anonymous_RedirectsToLogin(string url)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Theory]
    [InlineData("/FoundItems/Create")]
    [InlineData("/FoundItems/Edit/1")]
    public async Task Page_Student_RedirectsToAccessDenied(string url)
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Create_Officer_SeesTheFormWithAnErrorPlaceForEveryField()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/FoundItems/Create");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"found-item-form\"", html);
        foreach (var field in new[] { "itemName", "description", "location", "dateFound" })
        {
            Assert.Contains($"name=\"{field}\"", html);
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("src=\"/js/found-item-form.js", html);
    }

    // AC-2: the Description field tells the officer to enter a general description without distinguishing features.
    [Fact]
    public async Task Create_DescriptionField_ShowsTheGeneralDescriptionInstruction()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var html = await officer.GetStringAsync("/FoundItems/Create");

        Assert.Contains(DescriptionHint, html);
        Assert.Contains("aria-describedby=\"item-description-hint\"", html);
    }

    [Fact]
    public async Task Manage_LinksToTheRegisterForm()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var html = await officer.GetStringAsync("/FoundItems/Manage");

        Assert.Contains("href=\"/FoundItems/Create\"", html);
    }

    // ---------- Edit (US-13) ----------

    [Fact]
    public async Task Edit_Officer_SeesTheSameFormWithTheItemId()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/FoundItems/Edit/42");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"found-item-form\"", html);
        Assert.Contains("data-item-id=\"42\"", html);
        foreach (var field in new[] { "itemName", "description", "location", "dateFound" })
        {
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("src=\"/js/found-item-form.js", html);
    }

    // US-12 AC-2 also applies to the edit form.
    [Fact]
    public async Task Edit_DescriptionField_ShowsTheGeneralDescriptionInstruction()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var html = await officer.GetStringAsync("/FoundItems/Edit/42");

        Assert.Contains(DescriptionHint, html);
    }
}
