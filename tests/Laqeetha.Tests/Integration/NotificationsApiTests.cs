using System.Net;
using System.Text.Json;
using Laqeetha.Web.Business.Factories;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-21: EP-23 GET /api/notifications, EP-24 GET /api/notifications/unread-count,
// EP-25 POST /api/notifications/{id}/read. The notifications are seeded directly in the database.
public class NotificationsApiTests : IntegrationTestBase
{
    private const string ListUrl = "/api/notifications";
    private const string CountUrl = "/api/notifications/unread-count";

    public NotificationsApiTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string ReadUrl(int notificationId)
    {
        return $"/api/notifications/{notificationId}/read";
    }

    // Seeds three notifications for "me" (oldest Approved read, then Rejected, newest Closed) and one for another Student.
    private async Task<Seed> SeedAsync()
    {
        var me = await TestUsers.CreateStudentAsync(Factory, "me@test.ppu.edu", "S1001");
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S2002");
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var itemA = await TestFoundItems.CreateAsync(Factory, "Black Backpack", FoundItemStatus.Reserved);
        var itemB = await TestFoundItems.CreateAsync(Factory, "Blue Umbrella");
        var itemC = await TestFoundItems.CreateAsync(Factory, "Silver Watch", FoundItemStatus.Reserved);

        var approved = await TestClaims.CreateAsync(Factory, itemA.FoundItemId, me.Id, ClaimStatus.Approved, officer.Id);
        var rejected = await TestClaims.CreateAsync(Factory, itemB.FoundItemId, me.Id, ClaimStatus.Rejected, officer.Id);
        var closed = await TestClaims.CreateAsync(Factory, itemC.FoundItemId, me.Id, ClaimStatus.Closed);
        var othersClaim = await TestClaims.CreateAsync(Factory, itemB.FoundItemId, other.Id, ClaimStatus.Rejected, officer.Id);

        var start = new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Utc);
        var oldest = await TestNotifications.CreateAsync(Factory, approved, NotificationType.ClaimApproved, isRead: true, createdAt: start);
        var middle = await TestNotifications.CreateAsync(Factory, rejected, NotificationType.ClaimRejected, createdAt: start.AddHours(1));
        var newest = await TestNotifications.CreateAsync(Factory, closed, NotificationType.ClaimClosed, createdAt: start.AddHours(2));
        var others = await TestNotifications.CreateAsync(Factory, othersClaim, NotificationType.ClaimRejected, createdAt: start.AddHours(3));

        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, me.Email!, TestUsers.Password);
        return new Seed(client, oldest, middle, newest, others);
    }

    private record Seed(HttpClient Client, Notification Oldest, Notification Middle, Notification Newest, Notification Others);

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.Clone();
    }

    [Fact]
    public async Task List_OnlyMyNotifications_NewestFirst_WithTheUnreadCount_AndTheFixedMessages()
    {
        var seed = await SeedAsync();

        var response = await seed.Client.GetAsync(ListUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var root = await ReadJsonAsync(response);
        Assert.Equal(2, root.GetProperty("unreadCount").GetInt32());
        var items = root.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(
            new[] { seed.Newest.NotificationId, seed.Middle.NotificationId, seed.Oldest.NotificationId },
            items.Select(i => i.GetProperty("id").GetInt32()).ToArray());

        // The Notification shape, nothing else; message is the fixed text of the type.
        Assert.Equal(
            new[] { "claimId", "createdAt", "id", "isRead", "message", "type" },
            items[0].EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal("ClaimClosed", items[0].GetProperty("type").GetString());
        Assert.Equal(NotificationMessages.ClaimClosed, items[0].GetProperty("message").GetString());
        Assert.Equal(NotificationMessages.ClaimRejected, items[1].GetProperty("message").GetString());
        Assert.Equal(seed.Middle.ClaimId, items[1].GetProperty("claimId").GetInt32());
        Assert.False(items[1].GetProperty("isRead").GetBoolean());
        Assert.True(items[2].GetProperty("isRead").GetBoolean());
        Assert.EndsWith("Z", items[0].GetProperty("createdAt").GetString());
    }

    [Fact]
    public async Task List_NoNotifications_Gets200WithAnEmptyListAndZero()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var root = await ReadJsonAsync(await client.GetAsync(ListUrl));

        Assert.Empty(root.GetProperty("items").EnumerateArray());
        Assert.Equal(0, root.GetProperty("unreadCount").GetInt32());
    }

    [Fact]
    public async Task UnreadCount_CountsOnlyMyUnreadNotifications()
    {
        var seed = await SeedAsync();

        var response = await seed.Client.GetAsync(CountUrl);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var root = await ReadJsonAsync(response);
        Assert.Equal(new[] { "unreadCount" }, root.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal(2, root.GetProperty("unreadCount").GetInt32());
    }

    // AC-2 / AC-3: marking as read keeps the notification in the history and lowers the count.
    [Fact]
    public async Task MarkAsRead_KeepsTheNotification_AndTheCountDecreases()
    {
        var seed = await SeedAsync();

        var response = await AntiforgeryHelper.PostJsonAsync(seed.Client, ReadUrl(seed.Middle.NotificationId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var root = await ReadJsonAsync(response);
        Assert.Equal(seed.Middle.NotificationId, root.GetProperty("id").GetInt32());
        Assert.True(root.GetProperty("isRead").GetBoolean());

        Assert.Equal(1, (await ReadJsonAsync(await seed.Client.GetAsync(CountUrl))).GetProperty("unreadCount").GetInt32());
        var list = await ReadJsonAsync(await seed.Client.GetAsync(ListUrl));
        Assert.Equal(3, list.GetProperty("items").GetArrayLength());
        Assert.Equal(4, (await TestNotifications.AllAsync(Factory)).Count);
        Assert.True((await TestNotifications.AllAsync(Factory)).Single(n => n.NotificationId == seed.Middle.NotificationId).IsRead);
    }

    // Marking an already read notification again is allowed and changes nothing.
    [Fact]
    public async Task MarkAsRead_AlreadyRead_Gets200()
    {
        var seed = await SeedAsync();

        var response = await AntiforgeryHelper.PostJsonAsync(seed.Client, ReadUrl(seed.Oldest.NotificationId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, (await ReadJsonAsync(await seed.Client.GetAsync(CountUrl))).GetProperty("unreadCount").GetInt32());
    }

    [Fact]
    public async Task MarkAsRead_AnotherStudentsNotification_Gets403_AndItStaysUnread()
    {
        var seed = await SeedAsync();

        var response = await AntiforgeryHelper.PostJsonAsync(seed.Client, ReadUrl(seed.Others.NotificationId));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("FORBIDDEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.False((await TestNotifications.AllAsync(Factory)).Single(n => n.NotificationId == seed.Others.NotificationId).IsRead);
    }

    [Fact]
    public async Task MarkAsRead_MissingNotification_Gets404()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, ReadUrl(999999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task MarkAsRead_WithoutAntiforgeryToken_Gets400_AndItStaysUnread()
    {
        var seed = await SeedAsync();

        var response = await seed.Client.PostAsync(ReadUrl(seed.Middle.NotificationId), null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.False((await TestNotifications.AllAsync(Factory)).Single(n => n.NotificationId == seed.Middle.NotificationId).IsRead);
    }

    [Fact]
    public async Task Officer_Gets403_OnAllThreeEndpoints()
    {
        var seed = await SeedAsync();
        var officer = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "officer@test.ppu.edu", TestUsers.Password);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, ListUrl);
        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, CountUrl);
        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, ReadUrl(seed.Middle.NotificationId));

        Assert.False((await TestNotifications.AllAsync(Factory)).Single(n => n.NotificationId == seed.Middle.NotificationId).IsRead);
    }

    [Theory]
    [InlineData("GET", ListUrl)]
    [InlineData("GET", CountUrl)]
    [InlineData("POST", "/api/notifications/1/read")]
    public async Task Anonymous_Gets401(string method, string url)
    {
        await AccessAssertions.AnonymousGets401Async(Factory, new HttpMethod(method), url);
    }
}
