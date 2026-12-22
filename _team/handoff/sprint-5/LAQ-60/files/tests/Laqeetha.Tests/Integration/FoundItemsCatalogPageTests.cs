using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-03 /FoundItems (US-15): the Student catalog with search and filters.
// "Only Available items" and the filters themselves are tested on the API (EP-13, BrowseFoundItemsTests).
public class FoundItemsCatalogPageTests : IntegrationTestBase
{
    private const string Url = "/FoundItems";

    public FoundItemsCatalogPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Student_SeesTheFiltersWithAnErrorPlaceForEach_AndTheTable()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"filter-form\"", html);
        foreach (var field in new[] { "keyword", "location", "dateFrom", "dateTo" })
        {
            Assert.Contains($"name=\"{field}\"", html);
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("id=\"items-table\"", html);
        Assert.Contains("id=\"empty-state\"", html);
        Assert.Contains("src=\"/js/found-items-catalog.js", html);
        Assert.DoesNotContain("will appear here", html);
        Assert.DoesNotContain("<th>Status</th>", html);
    }

    // Each item links to its details page (PG-04); the search uses EP-13 with only the filters that have a value.
    [Fact]
    public async Task Script_SearchesWithEP13_AndLinksEachItemToItsDetailsPage()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var script = await student.GetStringAsync("/js/found-items-catalog.js");

        Assert.Contains("api.get(\"/api/found-items\"", script);
        Assert.Contains("\"/FoundItems/Details/\" + item.id", script);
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
    public async Task Officer_RedirectsToAccessDenied()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
