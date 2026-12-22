using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-05 /Claims/My (US-18): the Student's claims with the claim status and the item's current status.
// "Only my claims" and the current item status (Reserved, Returned) are tested on the API (EP-18, MyClaimsTests).
public class MyClaimsPageTests : IntegrationTestBase
{
    private const string Url = "/Claims/My";

    public MyClaimsPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Student_SeesTheClaimsTable_WithClaimStatusAndItemStatus()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"claims-table\"", html);
        Assert.Contains("<th>Item</th>", html);
        Assert.Contains("<th>Claim Status</th>", html);
        Assert.Contains("<th>Item Status</th>", html);
        Assert.Contains("id=\"empty-state\"", html);
        Assert.Contains("data-form-message", html);
        Assert.Contains("src=\"/js/my-claims.js", html);
    }

    // The script reads EP-18 and shows the item name, the claim status and the item's current status as text.
    [Fact]
    public async Task Script_ReadsEP18_AndShowsBothStatuses()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var script = await student.GetStringAsync("/js/my-claims.js");

        Assert.Contains("api.get(\"/api/claims/my\")", script);
        Assert.Contains("claim.itemName", script);
        Assert.Contains("claim.claimStatus", script);
        Assert.Contains("claim.itemStatus", script);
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
