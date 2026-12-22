using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-10 /FoundItems/Manage (US-16): the Security Officer list of every found item with filters,
// and the Delete action with confirmation (US-14).
// The filtering itself (any status, keyword, location, date range) is tested on the API (EP-13).
public class FoundItemsManagePageTests : IntegrationTestBase
{
    private const string Url = "/FoundItems/Manage";

    public FoundItemsManagePageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Officer_SeesTheFiltersWithAnErrorPlaceForEach_AndTheTable()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"filter-form\"", html);
        foreach (var field in new[] { "keyword", "location", "dateFrom", "dateTo" })
        {
            Assert.Contains($"name=\"{field}\"", html);
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("id=\"items-table\"", html);
        Assert.Contains("<th>Status</th>", html);
        Assert.Contains("id=\"empty-state\"", html);
        Assert.Contains("src=\"/js/found-items-manage.js", html);
        Assert.Contains("id=\"page-messages\"", html);
        Assert.DoesNotContain("will appear here", html);
    }

    // Each row links to the edit page only when the item is Available.
    [Fact]
    public async Task Script_LinksToEditForAvailableItemsOnly()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/found-items-manage.js");

        Assert.Contains("if (item.status === \"Available\")", script);
        Assert.Contains("\"/FoundItems/Edit/\" + item.id", script);
    }

    // US-14: Delete is offered only for Available items (AC-3), asks for a confirmation, calls EP-16,
    // and shows the API message (for example ITEM_HAS_CLAIMS, AC-2) as text when the item cannot be deleted.
    [Fact]
    public async Task Script_DeletesAvailableItemsAfterConfirmation_AndShowsTheApiMessage()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/found-items-manage.js");

        var availableOnly = script.IndexOf("if (item.status === \"Available\")", StringComparison.Ordinal);
        var deleteButton = script.IndexOf("api.setText(deleteButton, \"Delete\")", StringComparison.Ordinal);
        Assert.True(availableOnly >= 0 && deleteButton > availableOnly);
        Assert.Contains("window.confirm(", script);
        Assert.Contains("api.delete(\"/api/found-items/\" + item.id)", script);
        Assert.Contains("api.showMessage(pageMessages, result.error.message, \"error\")", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    [Fact]
    public async Task Anonymous_RedirectsToLogin()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Student_RedirectsToAccessDenied()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
