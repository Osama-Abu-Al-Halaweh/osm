using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-12 /Claims/Review and PG-13 /Claims/Review/{id} (US-19): the Security Officer review list and claim details.
// The data itself (all claims, the status filter, proof, item and claimant) is tested on the API (EP-19, EP-20).
public class ClaimsReviewPageTests : IntegrationTestBase
{
    public ClaimsReviewPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Officer_ReviewList_HasTheStatusFilterAndTheTable()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/Claims/Review");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("<select id=\"filter-status\" name=\"status\">", html);
        foreach (var status in new[] { "", "Pending", "Approved", "Rejected", "Closed" })
        {
            Assert.Contains($"<option value=\"{status}\">", html);
        }

        Assert.Contains("data-error-for=\"status\"", html);
        Assert.Contains("id=\"claims-table\"", html);
        Assert.Contains("<th>Claimant</th>", html);
        Assert.Contains("<th>Student ID</th>", html);
        Assert.Contains("src=\"/js/claims-review.js", html);
        Assert.DoesNotContain("id=\"claim-actions\"", html);
    }

    // AC-1: the list comes from EP-19 with the chosen status; each row links to PG-13.
    [Fact]
    public async Task ReviewListScript_UsesEP19WithTheStatus_AndLinksToTheDetailsPage()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/claims-review.js");

        Assert.Contains("\"/api/claims\" + (status ? \"?status=\" + encodeURIComponent(status) : \"\")", script);
        Assert.Contains("\"/Claims/Review/\" + claim.id", script);
        Assert.Contains("claim.claimant.studentId", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    // AC-2: the details page has places for the claim (proof), the claimant and the found item,
    // and a clearly marked, empty and hidden place for the Sprint 6 Approve and Reject actions.
    [Fact]
    public async Task Officer_DetailsPage_HasClaimClaimantItem_AndTheEmptyActionsPlace()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/Claims/Review/5");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("data-claim-id=\"5\"", html);
        Assert.Contains("data-claim=\"proofDetails\"", html);
        Assert.Contains("data-claimant=\"name\"", html);
        Assert.Contains("data-claimant=\"studentId\"", html);
        Assert.Contains("data-item=\"description\"", html);
        Assert.Contains("<section id=\"claim-actions\" class=\"card details-card\" hidden>", html);
        Assert.DoesNotContain("Approve", html);
        Assert.DoesNotContain("Reject", html);
        Assert.Contains("src=\"/js/claim-review-details.js", html);
    }

    // The details script reads EP-20 and EP-14 only; Approve and Reject are not implemented yet (Sprint 6).
    [Fact]
    public async Task DetailsScript_ReadsTheClaimAndItsItem_AndSendsNothing()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/claim-review-details.js");

        Assert.Contains("api.get(\"/api/claims/\" + claimId)", script);
        Assert.Contains("api.get(\"/api/found-items/\" + claim.foundItemId)", script);
        Assert.Contains("PLACE FOR SPRINT 6", script);
        Assert.DoesNotContain("api.post", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    [Theory]
    [InlineData("/Claims/Review")]
    [InlineData("/Claims/Review/5")]
    public async Task Anonymous_RedirectsToLogin(string url)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Theory]
    [InlineData("/Claims/Review")]
    [InlineData("/Claims/Review/5")]
    public async Task Student_RedirectsToAccessDenied(string url)
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync(url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
