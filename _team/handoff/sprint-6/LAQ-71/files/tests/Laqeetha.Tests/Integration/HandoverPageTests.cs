using System.Net;

namespace Laqeetha.Tests.Integration;

// US-23: the Handover page (PG-14) /Handovers/Create/{claimId} with "Confirm Recipient Identity".
public class HandoverPageTests : IntegrationTestBase
{
    public HandoverPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // Read-only recipient (name, Student ID), the confirmation button, and a complete button that starts disabled.
    [Fact]
    public async Task Officer_HandoverPage_HasTheReadOnlyRecipient_AndADisabledCompleteButton()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/Handovers/Create/7");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("data-claim-id=\"7\"", html);
        Assert.Contains("data-recipient=\"name\"", html);
        Assert.Contains("data-recipient=\"studentId\"", html);
        Assert.DoesNotContain("<input", html);   // nothing about the recipient is typed in
        Assert.Contains("<button type=\"button\" class=\"btn btn-secondary\" id=\"confirm-identity-button\">Confirm Recipient Identity</button>", html);
        Assert.Contains("<button type=\"button\" class=\"btn\" id=\"complete-handover-button\" disabled>Complete Handover</button>", html);
        Assert.Contains("href=\"/Claims/Review/7\"", html);
        Assert.Contains("src=\"/js/handover-create.js", html);
    }

    // The script reads EP-20, enables the complete button only after the confirmation,
    // and sends EP-26 with the claim id and identityConfirmed only (no Student ID).
    [Fact]
    public async Task Script_ReadsTheClaim_EnablesCompleteAfterConfirmation_AndPostsEP26()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var script = await officer.GetStringAsync("/js/handover-create.js");

        Assert.Contains("api.get(\"/api/claims/\" + claimId)", script);
        Assert.Contains("claim.claimStatus === \"Approved\" && claim.itemStatus === \"Reserved\"", script);
        Assert.Contains("completeButton.disabled = false;", script);
        Assert.Contains("if (!identityConfirmed) {", script);
        Assert.Contains("api.post(\"/api/handovers\", { claimId: claimId, identityConfirmed: true })", script);
        Assert.DoesNotContain("studentId:", script);
        Assert.Contains("api.showMessage(page, result.error.message, \"error\")", script);
        Assert.DoesNotContain("innerHTML", script);
    }

    [Fact]
    public async Task Anonymous_RedirectsToLogin()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/Handovers/Create/7");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Student_RedirectsToAccessDenied()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync("/Handovers/Create/7");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
