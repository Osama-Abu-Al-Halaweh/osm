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
    // and the hidden decision section with the Approve (US-20) and Reject (US-21) buttons.
    [Fact]
    public async Task Officer_DetailsPage_HasClaimClaimantItem_AndTheDecisionActions()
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
        Assert.Contains("<button type=\"button\" class=\"btn\" id=\"approve-button\">Approve Claim</button>", html);
        Assert.Contains("<button type=\"button\" class=\"btn btn-danger\" id=\"reject-button\">Reject Claim</button>", html);
        Assert.Contains("src=\"/js/claim-review-details.js", html);
    }

    // The details script reads EP-20 and EP-14 and fills the page as text.
    [Fact]
    public async Task DetailsScript_ReadsTheClaimAndItsItem()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/claim-review-details.js");

        Assert.Contains("api.get(\"/api/claims/\" + claimId)", script);
        Assert.Contains("api.get(\"/api/found-items/\" + claim.foundItemId)", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    // US-20: the actions are shown only for a Pending claim; Approve asks for a confirmation, calls EP-21,
    // shows a success message or the API message (409), and refreshes the details.
    [Fact]
    public async Task DetailsScript_ApprovesAPendingClaim_AfterAConfirmation()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/claim-review-details.js");

        Assert.Contains("actionsSection.hidden = claim.claimStatus !== \"Pending\";", script);
        Assert.Contains("window.confirm(", script);
        Assert.Contains("api.post(\"/api/claims/\" + claimId + \"/approve\")", script);
        Assert.Contains("await loadClaim();", script);
        Assert.Contains("api.showMessage(page, result.error.message, \"error\")", script);
        Assert.Contains("Claim approved.", script);
    }

    // US-21: Reject asks for a confirmation, calls EP-22, shows a success message or the API message (409),
    // and refreshes the details.
    [Fact]
    public async Task DetailsScript_RejectsAPendingClaim_AfterAConfirmation()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/claim-review-details.js");

        Assert.Contains("api.post(\"/api/claims/\" + claimId + \"/reject\")", script);
        Assert.Contains("rejectButton.addEventListener(\"click\", rejectClaim);", script);
        Assert.Contains("Claim rejected.", script);
        Assert.Equal(2, script.Split("window.confirm(").Length - 1);
    }

    // US-23: the details page links to the handover page (PG-14) for an Approved claim while the item is Reserved.
    [Fact]
    public async Task DetailsPage_LinksToTheHandoverPage_ForApprovedClaimsOnly()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var html = await officer.GetStringAsync("/Claims/Review/5");
        var script = await officer.GetStringAsync("/js/claim-review-details.js");

        Assert.Contains("<section id=\"handover-section\" class=\"card details-card\" hidden>", html);
        Assert.Contains("<a class=\"btn\" href=\"/Handovers/Create/5\">Record Handover</a>", html);
        Assert.Contains("handoverSection.hidden = !isApproved;", script);
        Assert.Contains("const canHandOver = isApproved && claim.itemStatus === \"Reserved\";", script);
        Assert.Contains("handoverLinkPlace.hidden = !canHandOver;", script);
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
