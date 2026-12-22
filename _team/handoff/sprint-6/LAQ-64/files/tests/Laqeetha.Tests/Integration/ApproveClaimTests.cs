using System.Net;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-19 / EP-21: POST /api/claims/{id}/approve.
public class ApproveClaimTests : IntegrationTestBase
{
    public ApproveClaimTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int claimId)
    {
        return $"/api/claims/{claimId}/approve";
    }

    private static Task<HttpResponseMessage> ApproveAsync(HttpClient client, int claimId)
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
    public async Task Officer_ApprovesPendingClaim_ClaimApproved_ItemReserved_WithReviewerTimeAndNotification()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await StudentAsync(1);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        // The clock is set before the login, so the 30-minute session window starts at this time.
        var now = new DateTimeOffset(2026, 12, 23, 10, 15, 0, TimeSpan.Zero);
        Factory.Clock.SetUtcNow(now);
        var (officer, client) = await LoginOfficerAsync();

        var response = await ApproveAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = Assert.Single(await TestClaims.AllAsync(Factory));
        Assert.Equal(ClaimStatus.Approved, saved.Status);
        Assert.Equal(officer.Id, saved.ReviewedById);
        Assert.Equal(now.UtcDateTime, saved.ReviewedAt);
        Assert.Equal(FoundItemStatus.Reserved, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);

        var notification = Assert.Single(await TestNotifications.AllAsync(Factory));
        Assert.Equal(NotificationType.ClaimApproved, notification.Type);
        Assert.Equal(student.Id, notification.RecipientId);
        Assert.Equal(claim.ClaimId, notification.ClaimId);
        Assert.False(notification.IsRead);

        // The Officer Claim shape with the new statuses.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal(claim.ClaimId, root.GetProperty("id").GetInt32());
        Assert.Equal("Approved", root.GetProperty("claimStatus").GetString());
        Assert.Equal("Reserved", root.GetProperty("itemStatus").GetString());
        Assert.Equal("S1001", root.GetProperty("claimant").GetProperty("studentId").GetString());
        Assert.EndsWith("Z", root.GetProperty("reviewedAt").GetString());
    }

    // BR-14 / BR-15: the other Pending claims are Closed, each with a ClaimClosed notification.
    // Claims that were already Rejected are not touched and get no new notification.
    [Fact]
    public async Task OtherPendingClaims_AreClosed_WithAClaimClosedNotificationEach()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (officer, client) = await LoginOfficerAsync();
        var winner = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        var otherA = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(2)).Id);
        var otherB = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(3)).Id);
        var rejected = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(4)).Id,
            ClaimStatus.Rejected, officer.Id);

        var response = await ApproveAsync(client, winner.ClaimId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var claims = (await TestClaims.AllAsync(Factory)).ToDictionary(c => c.ClaimId);
        Assert.Equal(ClaimStatus.Approved, claims[winner.ClaimId].Status);
        Assert.Equal(ClaimStatus.Closed, claims[otherA.ClaimId].Status);
        Assert.Equal(ClaimStatus.Closed, claims[otherB.ClaimId].Status);
        Assert.Null(claims[otherA.ClaimId].ReviewedById);
        Assert.Equal(ClaimStatus.Rejected, claims[rejected.ClaimId].Status);

        var notifications = await TestNotifications.AllAsync(Factory);
        Assert.Equal(3, notifications.Count);
        Assert.Equal(NotificationType.ClaimApproved, notifications.Single(n => n.ClaimId == winner.ClaimId).Type);
        Assert.Equal(NotificationType.ClaimClosed, notifications.Single(n => n.ClaimId == otherA.ClaimId).Type);
        Assert.Equal(NotificationType.ClaimClosed, notifications.Single(n => n.ClaimId == otherB.ClaimId).Type);
        Assert.Equal(otherA.ClaimantId, notifications.Single(n => n.ClaimId == otherA.ClaimId).RecipientId);
        Assert.DoesNotContain(notifications, n => n.ClaimId == rejected.ClaimId);
    }

    // Claims on ANOTHER item are not affected.
    [Fact]
    public async Task PendingClaimsOnAnotherItem_StayPending()
    {
        var item = await TestFoundItems.CreateAsync(Factory, "Black Backpack");
        var otherItem = await TestFoundItems.CreateAsync(Factory, "Blue Umbrella");
        var (_, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        var claimOnOtherItem = await TestClaims.CreateAsync(Factory, otherItem.FoundItemId, (await StudentAsync(2)).Id);

        var response = await ApproveAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var claims = (await TestClaims.AllAsync(Factory)).ToDictionary(c => c.ClaimId);
        Assert.Equal(ClaimStatus.Pending, claims[claimOnOtherItem.ClaimId].Status);
        Assert.Equal(FoundItemStatus.Available, (await TestFoundItems.FindAsync(Factory, otherItem.FoundItemId))!.Status);
    }

    [Theory]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task ClaimNotPending_Gets409ClaimNotPending_AndNothingChanges(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (officer, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id,
            status, status == ClaimStatus.Rejected ? officer.Id : null);
        var pending = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(2)).Id);

        var response = await ApproveAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);
        var claims = (await TestClaims.AllAsync(Factory)).ToDictionary(c => c.ClaimId);
        Assert.Equal(status, claims[claim.ClaimId].Status);
        Assert.Equal(ClaimStatus.Pending, claims[pending.ClaimId].Status);
        Assert.Equal(FoundItemStatus.Available, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);
        Assert.Empty(await TestNotifications.AllAsync(Factory));
    }

    // Approving the same claim twice: the second call gets 409 and nothing more is created.
    [Fact]
    public async Task AlreadyApprovedClaim_Gets409ClaimNotPending()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        await ApproveAsync(client, claim.ClaimId);

        var response = await ApproveAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Single(await TestNotifications.AllAsync(Factory));
    }

    // A Pending claim on an item that is not Available (data written directly for the test): 409, nothing changes.
    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task ItemNotAvailable_Gets409ItemNotAvailable_AndNothingChanges(string itemStatus)
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: itemStatus);
        var (_, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);

        var response = await ApproveAsync(client, claim.ClaimId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Equal(ClaimStatus.Pending, Assert.Single(await TestClaims.AllAsync(Factory)).Status);
        Assert.Equal(itemStatus, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);
        Assert.Empty(await TestNotifications.AllAsync(Factory));
    }

    [Fact]
    public async Task MissingClaim_Gets404()
    {
        var (_, client) = await LoginOfficerAsync();

        var response = await ApproveAsync(client, 999999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // NFR-08: two approvals of two claims on the same item at the same time.
    // Deterministic: a test session holds the item-row lock, both requests are sent and the test waits until
    // SQL Server shows BOTH blocked; then the lock is released and they run one after the other.
    // Whichever runs first wins; the other one finds its claim Closed.
    [Fact]
    public async Task TwoSimultaneousApprovals_ExactlyOneApproved_TheOtherClosedWithANotification()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginOfficerAsync();
        var claimA = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        var claimB = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(2)).Id);

        var holder = await ItemRowLockSession.StartAsync(Factory);
        await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var approveA = ApproveAsync(client, claimA.ClaimId);
        var approveB = ApproveAsync(client, claimB.ClaimId);
        await ItemRowLockSession.WaitForBlockedRequestsAsync(Factory, 2);
        Assert.False(approveA.IsCompleted);
        Assert.False(approveB.IsCompleted);

        await holder.DisposeAsync();   // rollback: releases the lock
        var responses = await Task.WhenAll(approveA, approveB).WaitAsync(TimeSpan.FromSeconds(30));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        var loser = Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(loser)).Code);

        var claims = await TestClaims.AllAsync(Factory);
        var approved = Assert.Single(claims, c => c.Status == ClaimStatus.Approved);
        var closed = Assert.Single(claims, c => c.Status == ClaimStatus.Closed);
        Assert.Equal(FoundItemStatus.Reserved, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);

        var notifications = await TestNotifications.AllAsync(Factory);
        Assert.Equal(2, notifications.Count);
        Assert.Equal(NotificationType.ClaimApproved, notifications.Single(n => n.ClaimId == approved.ClaimId).Type);
        Assert.Equal(NotificationType.ClaimClosed, notifications.Single(n => n.ClaimId == closed.ClaimId).Type);
    }

    // A Submit (new claim) and an Approve on the same item at the same time never leave a Pending claim on a
    // Reserved item: if the Submit runs first, the Approve closes the new claim; if the Approve runs first,
    // the Submit gets 409 ITEM_NOT_AVAILABLE and saves nothing. Same deterministic waiting as above.
    [Fact]
    public async Task SimultaneousSubmitAndApprove_NeverLeaveAPendingClaimOnAReservedItem()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, officerClient) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);
        var submitter = await StudentAsync(2);
        var studentClient = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, submitter.Email!, TestUsers.Password);

        var holder = await ItemRowLockSession.StartAsync(Factory);
        await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var submit = AntiforgeryHelper.PostJsonAsync(studentClient, "/api/claims",
            new { foundItemId = item.FoundItemId, proofDetails = "It is mine." });
        var approve = ApproveAsync(officerClient, claim.ClaimId);
        await ItemRowLockSession.WaitForBlockedRequestsAsync(Factory, 2);

        await holder.DisposeAsync();
        var submitResponse = await submit.WaitAsync(TimeSpan.FromSeconds(30));
        var approveResponse = await approve.WaitAsync(TimeSpan.FromSeconds(30));

        Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);
        Assert.Equal(FoundItemStatus.Reserved, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.Status);
        var claims = await TestClaims.AllAsync(Factory);
        Assert.DoesNotContain(claims, c => c.Status == ClaimStatus.Pending);
        Assert.Equal(ClaimStatus.Approved, claims.Single(c => c.ClaimId == claim.ClaimId).Status);

        if (submitResponse.StatusCode == HttpStatusCode.Created)
        {
            // The Submit ran first: its claim was Closed by the Approve, with a ClaimClosed notification.
            var submitted = claims.Single(c => c.ClaimantId == submitter.Id);
            Assert.Equal(ClaimStatus.Closed, submitted.Status);
            var notifications = await TestNotifications.AllAsync(Factory);
            Assert.Equal(NotificationType.ClaimClosed, notifications.Single(n => n.ClaimId == submitted.ClaimId).Type);
        }
        else
        {
            // The Approve ran first: the Submit saw a Reserved item.
            Assert.Equal(HttpStatusCode.Conflict, submitResponse.StatusCode);
            Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(submitResponse)).Code);
            Assert.Single(claims);
        }
    }

    // The Approve takes the item-row lock FIRST and waits while another transaction holds it.
    // When that transaction commits the claim as Closed (like an approval of another claim), the Approve sees it.
    [Fact]
    public async Task Approve_WaitsForTheItemRowLock_ThenSeesTheCommittedChange()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var (_, client) = await LoginOfficerAsync();
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, (await StudentAsync(1)).Id);

        await using var holder = await ItemRowLockSession.StartAsync(Factory);
        await holder.FoundItems.LockByIdAsync(item.FoundItemId);

        var approve = ApproveAsync(client, claim.ClaimId);
        var blocked = await ItemRowLockSession.WaitForSessionsBlockedByAsync(Factory, holder.SessionId);
        Assert.NotEmpty(blocked);
        Assert.False(approve.IsCompleted);

        var heldClaim = await holder.Db.Claims.FindAsync(claim.ClaimId);
        heldClaim!.Status = ClaimStatus.Closed;
        await holder.Db.SaveChangesAsync();
        await holder.Transaction.CommitAsync();

        var response = await approve.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("CLAIM_NOT_PENDING", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.Empty(await TestNotifications.AllAsync(Factory));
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
