using System.Net;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-16 / EP-17: POST /api/claims { foundItemId, proofDetails }.
public class SubmitClaimTests : IntegrationTestBase
{
    private const string Url = "/api/claims";

    public SubmitClaimTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static Task<HttpResponseMessage> SubmitAsync(HttpClient client, object body)
    {
        return AntiforgeryHelper.PostJsonAsync(client, Url, body);
    }

    private async Task<(User Student, HttpClient Client)> LoginStudentAsync(
        string email = "student@test.ppu.edu", string studentId = "S1001")
    {
        var student = await TestUsers.CreateStudentAsync(Factory, email, studentId);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, email, TestUsers.Password);
        return (student, client);
    }

    [Fact]
    public async Task Student_AvailableItem_Gets201Pending_LinkedToTheCallerAndTheItem()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (student, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "  My initials S.H. are inside.  " });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var claim = Assert.Single(await TestClaims.AllAsync(Factory));
        Assert.Equal($"/api/claims/{claim.ClaimId}", response.Headers.Location?.OriginalString);
        Assert.Equal(student.Id, claim.ClaimantId);
        Assert.Equal(item.FoundItemId, claim.FoundItemId);
        Assert.Equal(ClaimStatus.Pending, claim.Status);
        Assert.Equal("My initials S.H. are inside.", claim.ProofDetails);
        Assert.Null(claim.ReviewedById);

        // The Student Claim shape, nothing else.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal(
            new[] { "claimStatus", "createdAt", "foundItemId", "id", "itemName", "itemStatus", "proofDetails" },
            root.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal(claim.ClaimId, root.GetProperty("id").GetInt32());
        Assert.Equal("Black Backpack", root.GetProperty("itemName").GetString());
        Assert.Equal("Pending", root.GetProperty("claimStatus").GetString());
        Assert.Equal("Available", root.GetProperty("itemStatus").GetString());
        Assert.EndsWith("Z", root.GetProperty("createdAt").GetString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task EmptyProofDetails_Gets400NextToTheField_AndNothingIsSaved(string? proofDetails)
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("proofDetails"));
        Assert.Empty(await TestClaims.AllAsync(Factory));
    }

    [Fact]
    public async Task ProofDetailsLongerThan2000_Gets400()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = new string('a', 2001) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("proofDetails"));
        Assert.Empty(await TestClaims.AllAsync(Factory));
    }

    [Fact]
    public async Task MissingFoundItemId_Gets400NextToTheField()
    {
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { proofDetails = "Mine." });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("foundItemId"));
    }

    [Fact]
    public async Task MissingItem_Gets404()
    {
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = 999999, proofDetails = "Mine." });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Check order: 404 before 400.
    [Fact]
    public async Task MissingItemAndEmptyProof_Gets404()
    {
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = 999999, proofDetails = "" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task NotAvailableItem_Gets409ItemNotAvailable_AndNothingIsSaved(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: status);
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "Mine." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await TestClaims.AllAsync(Factory));
    }

    // Check order: 400 before 409.
    [Fact]
    public async Task ReservedItemAndEmptyProof_Gets400()
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: FoundItemStatus.Reserved);
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = " " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SecondClaimWhileTheFirstIsPending_Gets409ClaimAlreadyPending()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginStudentAsync();
        await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "Mine." });

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "Really mine." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_ALREADY_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Single(await TestClaims.AllAsync(Factory));
    }

    // Another Student's Pending claim does not block this Student.
    [Fact]
    public async Task AnotherStudentsPendingClaim_DoesNotBlock()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S2002");
        await TestClaims.CreateAsync(Factory, item.FoundItemId, other.Id);
        var (_, client) = await LoginStudentAsync();

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "Mine." });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(2, (await TestClaims.AllAsync(Factory)).Count);
    }

    // After a Rejected or Closed claim, a new claim is accepted while the item is Available.
    [Theory]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task NewClaimAfterRejectedOrClosed_Gets201(string earlierStatus)
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var (student, client) = await LoginStudentAsync();
        await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id, earlierStatus,
            earlierStatus == ClaimStatus.Rejected ? officer.Id : null);

        var response = await SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "More proof." });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var claims = await TestClaims.AllAsync(Factory);
        Assert.Equal(2, claims.Count);
        Assert.Equal(ClaimStatus.Pending, claims[1].Status);
    }

    // The operation takes the TT-13 item-row lock first: while another transaction holds the item's lock,
    // the request waits; when that transaction commits the item as Reserved (like an Approve), the request sees it.
    [Fact]
    public async Task Submit_WaitsForTheItemRowLock_ThenSeesTheCommittedStatus()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginStudentAsync();

        await using var holder = await ItemRowLockSession.StartAsync(Factory);
        var locked = await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var submit = SubmitAsync(client, new { foundItemId = item.FoundItemId, proofDetails = "Mine." });

        var blocked = await ItemRowLockSession.WaitForSessionsBlockedByAsync(Factory, holder.SessionId);
        Assert.NotEmpty(blocked);
        Assert.False(submit.IsCompleted);

        locked!.Status = FoundItemStatus.Reserved;
        await holder.Db.SaveChangesAsync();
        await holder.Transaction.CommitAsync();

        var response = await submit.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await TestClaims.AllAsync(Factory));
    }

    [Fact]
    public async Task Officer_Gets403_AndNothingIsSaved()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, Url);

        Assert.Empty(await TestClaims.AllAsync(Factory));
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginStudentAsync();

        var response = await client.PostAsync(Url,
            System.Net.Http.Json.JsonContent.Create(new { foundItemId = item.FoundItemId, proofDetails = "Mine." }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await TestClaims.AllAsync(Factory));
    }
}
