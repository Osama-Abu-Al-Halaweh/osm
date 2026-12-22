using System.Net;
using System.Text.Json;
using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-22 / EP-26: POST /api/handovers { claimId, identityConfirmed }.
public class RecordHandoverTests : IntegrationTestBase
{
    private const string Url = "/api/handovers";

    public RecordHandoverTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static Task<HttpResponseMessage> RecordAsync(HttpClient client, object body)
    {
        return AntiforgeryHelper.PostJsonAsync(client, Url, body);
    }

    private async Task<(User Officer, HttpClient Client)> LoginOfficerAsync()
    {
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, officer.Email!, TestUsers.Password);
        return (officer, client);
    }

    // An Approved claim on a Reserved item (the state after FR-19), ready to be handed over.
    private async Task<(FoundItem Item, Claim Claim)> ApprovedClaimAsync(int reviewerId, string itemStatus = FoundItemStatus.Reserved)
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: itemStatus);
        var student = await TestUsers.CreateStudentAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id, ClaimStatus.Approved, reviewerId);
        return (item, claim);
    }

    private async Task<List<Handover>> AllHandoversAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Handovers.OrderBy(h => h.HandoverId).ToListAsync();
    }

    private async Task<string> ItemStatusAsync(FoundItem item)
    {
        return (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status;
    }

    [Fact]
    public async Task Confirmed_Gets201_RecordsClaimOfficerAndTime_AndTheItemIsReturned()
    {
        // The clock is set before the login, so the 30-minute session window starts at this time.
        var now = new DateTimeOffset(2026, 12, 23, 12, 30, 0, TimeSpan.Zero);
        Factory.Clock.SetUtcNow(now);
        var (officer, client) = await LoginOfficerAsync();
        var (item, claim) = await ApprovedClaimAsync(officer.Id);

        var response = await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var handover = Assert.Single(await AllHandoversAsync());
        Assert.Equal($"/api/handovers/{handover.HandoverId}", response.Headers.Location?.OriginalString);
        Assert.Equal(claim.ClaimId, handover.ClaimId);
        Assert.Equal(officer.Id, handover.OfficerId);
        Assert.Equal(now.UtcDateTime, handover.HandoverAt);
        Assert.Equal(FoundItemStatus.Returned, await ItemStatusAsync(item));
        Assert.Equal(ClaimStatus.Approved, Assert.Single(await TestClaims.AllAsync(Factory)).Status);

        // The Handover shape, nothing else.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal(
            new[] { "claimId", "handoverAt", "id", "officerId" },
            root.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal(officer.Id, root.GetProperty("officerId").GetInt32());
        Assert.EndsWith("Z", root.GetProperty("handoverAt").GetString());
    }

    // API-D5: without identityConfirmed = true nothing is recorded and the item stays Reserved.
    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public async Task NotConfirmed_Gets400HandoverNotConfirmed_AndNothingIsRecorded(bool? identityConfirmed)
    {
        var (officer, client) = await LoginOfficerAsync();
        var (item, claim) = await ApprovedClaimAsync(officer.Id);

        var response = await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("HANDOVER_NOT_CONFIRMED", error.Code);
        Assert.True(error.Errors!.ContainsKey("identityConfirmed"));
        Assert.Empty(await AllHandoversAsync());
        Assert.Equal(FoundItemStatus.Reserved, await ItemStatusAsync(item));
    }

    [Fact]
    public async Task MissingClaimId_Gets400NextToTheField()
    {
        var (_, client) = await LoginOfficerAsync();

        var response = await RecordAsync(client, new { identityConfirmed = true });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("claimId"));
    }

    [Fact]
    public async Task MissingClaim_Gets404_EvenWithoutTheConfirmation()
    {
        var (_, client) = await LoginOfficerAsync();

        var response = await RecordAsync(client, new { claimId = 999999, identityConfirmed = false });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Theory]
    [InlineData(ClaimStatus.Pending)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotApproved_Gets409ClaimNotApproved_AndNothingIsRecorded(string status)
    {
        var (officer, client) = await LoginOfficerAsync();
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await TestUsers.CreateStudentAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id, status,
            status == ClaimStatus.Rejected ? officer.Id : null);

        var response = await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_APPROVED", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await AllHandoversAsync());
        Assert.Equal(FoundItemStatus.Available, await ItemStatusAsync(item));
    }

    [Theory]
    [InlineData(FoundItemStatus.Returned)]
    [InlineData(FoundItemStatus.Available)]
    public async Task ItemNotReserved_Gets409ItemNotReserved_AndNothingIsRecorded(string itemStatus)
    {
        var (officer, client) = await LoginOfficerAsync();
        var (item, claim) = await ApprovedClaimAsync(officer.Id, itemStatus);

        var response = await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_RESERVED", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await AllHandoversAsync());
        Assert.Equal(itemStatus, await ItemStatusAsync(item));
    }

    // No Student ID (or Officer ID) is accepted as input: extra fields are ignored,
    // the Officer is always the caller from the session.
    [Fact]
    public async Task ExtraStudentAndOfficerIds_AreIgnored_TheOfficerComesFromTheSession()
    {
        var (officer, client) = await LoginOfficerAsync();
        var (_, claim) = await ApprovedClaimAsync(officer.Id);

        var response = await RecordAsync(client,
            new { claimId = claim.ClaimId, identityConfirmed = true, studentId = "S9999", officerId = 123456 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(officer.Id, Assert.Single(await AllHandoversAsync()).OfficerId);
    }

    [Fact]
    public async Task SecondHandoverOfTheSameClaim_Gets409ItemNotReserved()
    {
        var (officer, client) = await LoginOfficerAsync();
        var (_, claim) = await ApprovedClaimAsync(officer.Id);
        await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });

        var response = await RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_RESERVED", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Single(await AllHandoversAsync());
    }

    // Two handovers of the same claim at the same time can never both succeed.
    // Deterministic: a test session holds the item-row lock, both requests are sent and the test waits until
    // SQL Server shows BOTH blocked; then the lock is released and they run one after the other.
    [Fact]
    public async Task TwoSimultaneousHandovers_OnlyOneSucceeds()
    {
        var (officer, client) = await LoginOfficerAsync();
        var (item, claim) = await ApprovedClaimAsync(officer.Id);

        var holder = await ItemRowLockSession.StartAsync(Factory);
        await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var first = RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });
        var second = RecordAsync(client, new { claimId = claim.ClaimId, identityConfirmed = true });
        await ItemRowLockSession.WaitForBlockedRequestsAsync(Factory, 2);
        Assert.False(first.IsCompleted);
        Assert.False(second.IsCompleted);

        await holder.DisposeAsync();   // rollback: releases the lock
        var responses = await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(30));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        var loser = Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("ITEM_NOT_RESERVED", (await ApiErrorReader.ReadAsync(loser)).Code);
        Assert.Single(await AllHandoversAsync());
        Assert.Equal(FoundItemStatus.Returned, await ItemStatusAsync(item));
    }

    [Fact]
    public async Task Student_Gets403_AndNothingIsRecorded()
    {
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var (item, claim) = await ApprovedClaimAsync(officer.Id);
        var student = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "student@test.ppu.edu", TestUsers.Password);

        await AccessAssertions.Gets403Async(student, HttpMethod.Post, Url);

        Assert.Empty(await AllHandoversAsync());
        Assert.Equal(FoundItemStatus.Reserved, await ItemStatusAsync(item));
        Assert.Equal(ClaimStatus.Approved, (await TestClaims.AllAsync(Factory)).Single(c => c.ClaimId == claim.ClaimId).Status);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400_AndNothingIsRecorded()
    {
        var (officer, client) = await LoginOfficerAsync();
        var (item, claim) = await ApprovedClaimAsync(officer.Id);

        var response = await client.PostAsync(Url,
            System.Net.Http.Json.JsonContent.Create(new { claimId = claim.ClaimId, identityConfirmed = true }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await AllHandoversAsync());
        Assert.Equal(FoundItemStatus.Reserved, await ItemStatusAsync(item));
    }
}
