using System.Net;
using System.Text.RegularExpressions;

namespace Laqeetha.Tests.Integration;

// PG-04 /FoundItems/Details/{id} (US-17): one found item and the Claim form.
// Saving the claim, the 400 for empty proof and the 409 codes are tested on the API (EP-17, SubmitClaimTests).
public class FoundItemDetailsPageTests : IntegrationTestBase
{
    public FoundItemDetailsPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // US-12 AC-3 on this page: a Student sees only Item Name, Description, Location, Date Found and Status.
    [Fact]
    public async Task Student_SeesOnlyTheFiveItemFields_AndTheClaimForm()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/FoundItems/Details/7");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("data-item-id=\"7\"", html);

        var labels = Regex.Matches(html, "<dt>([^<]+)</dt>").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(new[] { "Item Name", "Description", "Location", "Date Found", "Status" }, labels);
        var detailFields = Regex.Matches(html, "data-detail=\"([^\"]+)\"").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(new[] { "itemName", "description", "location", "dateFound", "status" }, detailFields);

        Assert.Contains("id=\"claim-form\"", html);
        Assert.Contains("name=\"proofDetails\"", html);
        Assert.Contains("maxlength=\"2000\"", html);
        Assert.Contains("data-error-for=\"proofDetails\"", html);
        Assert.Contains("data-form-message", html);
        Assert.Contains("src=\"/js/found-item-details.js", html);
    }

    // The script loads EP-14, posts { foundItemId, proofDetails } to EP-17, shows errors through api.showErrors,
    // and only ever shows the five Student fields (never createdAt), as text.
    [Fact]
    public async Task Script_LoadsTheItem_AndPostsTheClaim()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var script = await student.GetStringAsync("/js/found-item-details.js");

        Assert.Contains("api.get(\"/api/found-items/\" + itemId)", script);
        Assert.Contains("api.post(\"/api/claims\"", script);
        Assert.Contains("foundItemId: itemId", script);
        Assert.Contains("api.showErrors(form, result.error)", script);
        Assert.Contains("[\"itemName\", \"description\", \"location\", \"dateFound\", \"status\"]", script);
        Assert.DoesNotContain("createdAt", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    [Fact]
    public async Task Anonymous_RedirectsToLogin()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/FoundItems/Details/1");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Officer_RedirectsToAccessDenied()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/FoundItems/Details/1");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
