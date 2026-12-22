using System.Net;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-20 / EP-22: POST /api/claims/{id}/reject.
public class RejectClaimTests : IntegrationTestBase
{
    public RejectClaimTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int claimId)
    {
        return $"/api/claims/{claimId}/reject";
    }

    private static Task<HttpResponseMessage> RejectAsync(HttpClient client, int claimId)
    {
        return AntiforgeryHelper.PostJsonAsync(client, Url(claimId));
    }

    private async Task<(User Officer, HttpClient Client)> LoginOfficerAsync()
    {
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, officer.Email!, TestUsers.Password);
        return (officer, client);
    }

    private Task<User> StudentAsync(int number)
    {
        return TestUsers.CreateStudentAsync(Factory, $"student{number}@test.ppu.edu", $"S100{number}");
    }

    [Fact]
    public async Task Officer_RejectsPendingClaim_WithReviewerTime_OneNotification_ItemUnchanged()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await StudentAsync(1);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        var otherPending = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(2)).Id);
        // The clock is set before the login, so the 30-minute session window starts at this time.
        var now = new DateTimeOffset(2026, 12, 23, 11, 0, 0, TimeSpan.Zero);
        Factory.Clock.SetUtcNow(now);
        var (officer, client) = await LoginOfficerAsync();

        var response = await RejectAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var claims = (await TestClaims.AllAsync(Factory)).ToDictionary(c => c.ClaimId);
        Assert.Equal(ClaimStatus.Rejected, claims[claim.ClaimId].Status);
        Assert.Equal(officer.Id, claims[claim.ClaimId].ReviewedById);
        Assert.Equal(now.UtcDateTime, claims[claim.ClaimId].ReviewedAt);
        Assert.Equal(ClaimStatus.Pending, claims[otherPending.ClaimId].Status);
        Assert.Equal(FoundItemStatus.Available, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);

        var notification = Assert.Single(await TestNotifications.AllAsync(Factory));
        Assert.Equal(NotificationType.ClaimRejected, notification.Type);
        Assert.Equal(student.Id, notification.RecipientId);
        Assert.Equal(claim.ClaimId, notification.ClaimId);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Rejected", json.RootElement.GetProperty("claimStatus").GetString());
        Assert.Equal("Available", json.RootElement.GetProperty("itemStatus").GetString());
        Assert.EndsWith("Z", json.RootElement.GetProperty("reviewedAt").GetString());
    }

    [Theory]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotPending_Gets409ClaimNotPending_AndNothingChanges(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory,
            status: status == ClaimStatus.Approved ? FoundItemStatus.Reserved : FoundItemStatus.Available);
        var (officer, client) = await LoginOfficerAsync();
        var isReviewed = status == ClaimStatus.Approved || status == ClaimStatus.Rejected;
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id,
            status, isReviewed ? officer.Id : null);

        var response = await RejectAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Equal(status, Assert.Single(await TestClaims.AllAsync(Factory)).Status);
        Assert.Empty(await TestNotifications.AllAsync(Factory));
    }

    [Fact]
    public async Task MissingClaim_Gets404()
    {
        var (_, client) = await LoginOfficerAsync();

        var response = await RejectAsync(client, 999999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // A reject never overwrites a claim that an approval closed at the same moment.
    // Deterministic: a test session holds the item-row lock and, like an approval of another claim, closes this claim
    // and adds its ClaimClosed notification. The reject waits for the lock, then reads the claim and sees Closed.
    [Fact]
    public async Task Reject_WaitsForTheItemRowLock_AndNeverOverwritesAClaimClosedByAnApproval()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (officer, client) = await LoginOfficerAsync();
        var winner = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(2)).Id);

        await using var holder = await ItemRowLockSession.StartAsync(Factory);
        var lockedItem = await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var reject = RejectAsync(client, claim.ClaimId);
        var blocked = await ItemRowLockSession.WaitForSessionsBlockedByAsync(Factory, holder.SessionId);
        Assert.NotEmpty(blocked);
        Assert.False(reject.IsCompleted);

        // The "approval" in the holder session: winner Approved, item Reserved, this claim Closed + ClaimClosed.
        var heldWinner = await holder.Db.Claims.FindAsync(winner.ClaimId);
        heldWinner!.Status = ClaimStatus.Approved;
        heldWinner.ReviewedById = officer.Id;
        heldWinner.ReviewedAt = DateTime.UtcNow;
        lockedItem!.Status = FoundItemStatus.Reserved;
        var heldClaim = await holder.Db.Claims.FindAsync(claim.ClaimId);
        heldClaim!.Status = ClaimStatus.Closed;
        holder.Db.Notifications.Add(new Notification
        {
            RecipientId = heldClaim.ClaimantId,
            ClaimId = heldClaim.ClaimId,
            Type = NotificationType.ClaimClosed,
            CreatedAt = DateTime.UtcNow
        });
        await holder.Db.SaveChangesAsync();
        await holder.Transaction.CommitAsync();

        var response = await reject.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);

        var saved = (await TestClaims.AllAsync(Factory)).Single(c => c.ClaimId == claim.ClaimId);
        Assert.Equal(ClaimStatus.Closed, saved.Status);
        Assert.Null(saved.ReviewedById);
        var notification = Assert.Single(await TestNotifications.AllAsync(Factory));
        Assert.Equal(NotificationType.ClaimClosed, notification.Type);
    }

    [Fact]
    public async Task Student_Gets403_AndNothingChanges()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await StudentAsync(1);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);

        await AccessAssertions.Gets403Async(client, HttpMethod.Post, Url(claim.ClaimId));

        Assert.Equal(ClaimStatus.Pending, Assert.Single(await TestClaims.AllAsync(Factory)).Status);
        Assert.Empty(await TestNotifications.AllAsync(Factory));
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, Url(1));
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400_AndNothingChanges()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);

        var response = await client.PostAsync(Url(claim.ClaimId), null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Equal(ClaimStatus.Pending, Assert.Single(await TestClaims.AllAsync(Factory)).Status);
    }
}
