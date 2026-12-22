using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-15 / EP-13 GET /api/found-items (browse, search, filter) and EP-14 GET /api/found-items/{id}.
public class BrowseFoundItemsTests : IntegrationTestBase
{
    private const string Url = "/api/found-items";

    public BrowseFoundItemsTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static async Task<List<JsonElement>> ReadItemsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("items").EnumerateArray().ToList();
    }

    private static List<string?> Names(List<JsonElement> items)
    {
        return items.Select(i => i.GetProperty("itemName").GetString()).ToList();
    }

    private async Task CreateOneItemPerStatusAsync()
    {
        await TestFoundItems.CreateAsync(Factory, "Available Item", FoundItemStatus.Available);
        await TestFoundItems.CreateAsync(Factory, "Reserved Item", FoundItemStatus.Reserved);
        await TestFoundItems.CreateAsync(Factory, "Returned Item", FoundItemStatus.Returned);
    }

    // ---------- EP-13 list ----------

    [Fact]
    public async Task Student_GetsOnlyAvailableItems()
    {
        await CreateOneItemPerStatusAsync();
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var items = await ReadItemsAsync(await student.GetAsync(Url));

        Assert.Equal(new[] { "Available Item" }, Names(items));
    }

    [Fact]
    public async Task Officer_GetsEveryStatus_WithCreatedAt()
    {
        await CreateOneItemPerStatusAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var items = await ReadItemsAsync(await officer.GetAsync(Url));

        Assert.Equal(new[] { "Available", "Reserved", "Returned" },
            items.Select(i => i.GetProperty("status").GetString()).Order());
        Assert.All(items, i => Assert.True(i.TryGetProperty("createdAt", out _)));
    }

    // US-12 AC-3 / BR-08: the Student response has only id, itemName, description, location, dateFound and status.
    [Fact]
    public async Task Student_Response_HasOnlyTheFiveFieldsAndTheId()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var expected = new[] { "dateFound", "description", "id", "itemName", "location", "status" };

        var listItem = (await ReadItemsAsync(await student.GetAsync(Url))).Single();
        var oneItem = await (await student.GetAsync($"{Url}/{item.FoundItemId}")).Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(expected, listItem.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal(expected, oneItem.EnumerateObject().Select(p => p.Name).Order());
    }

    [Fact]
    public async Task Keyword_MatchesItemNameOrDescription_CaseInsensitive()
    {
        await TestFoundItems.CreateAsync(Factory, "Black Wallet");
        await TestFoundItems.CreateAsync(Factory, "Blue Bottle", description: "Bottle with a wallet sticker.");
        await TestFoundItems.CreateAsync(Factory, "Red Umbrella");
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var items = await ReadItemsAsync(await student.GetAsync($"{Url}?keyword=WALLET"));

        Assert.Equal(new[] { "Black Wallet", "Blue Bottle" }, Names(items).Order());
    }

    [Fact]
    public async Task Keyword_Location_AndDateRange_Combine_DatesInclusive()
    {
        var day = new DateOnly(2026, 12, 10);
        await TestFoundItems.CreateAsync(Factory, "Phone A", location: "Main Library", dateFound: day);
        await TestFoundItems.CreateAsync(Factory, "Phone B", location: "Main Library", dateFound: day.AddDays(2));
        await TestFoundItems.CreateAsync(Factory, "Phone C", location: "Cafeteria", dateFound: day);
        await TestFoundItems.CreateAsync(Factory, "Phone D", location: "Main Library", dateFound: day.AddDays(3));
        await TestFoundItems.CreateAsync(Factory, "Keys", location: "Main Library", dateFound: day);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var items = await ReadItemsAsync(await officer.GetAsync(
            $"{Url}?keyword=phone&location=library&dateFrom=2026-12-10&dateTo=2026-12-12"));

        Assert.Equal(new[] { "Phone A", "Phone B" }, Names(items).Order());
    }

    [Fact]
    public async Task Officer_Filters_MatchItemsInAnyStatus()
    {
        await TestFoundItems.CreateAsync(Factory, "Reserved Phone", FoundItemStatus.Reserved);
        await TestFoundItems.CreateAsync(Factory, "Returned Phone", FoundItemStatus.Returned);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var items = await ReadItemsAsync(await officer.GetAsync($"{Url}?keyword=phone"));

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public async Task NoMatch_Gets200_WithAnEmptyList()
    {
        await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var items = await ReadItemsAsync(await student.GetAsync($"{Url}?keyword=nothing-like-this"));

        Assert.Empty(items);
    }

    [Theory]
    [InlineData("dateFrom=2026-13-01", "dateFrom")]
    [InlineData("dateTo=yesterday", "dateTo")]
    [InlineData("dateFrom=2026-12-10&dateTo=2026-12-09", "dateTo")]
    public async Task InvalidDates_Get400WithTheFieldError(string query, string field)
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync($"{Url}?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field));
    }

    [Fact]
    public async Task List_Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, Url);
    }

    // ---------- EP-14 one item ----------

    [Fact]
    public async Task GetById_Student_AvailableItem_Gets200()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync($"{Url}/{item.FoundItemId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(item.ItemName, body.GetProperty("itemName").GetString());
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task GetById_Student_NotAvailableItem_Gets404_WithoutData(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory, "Secret Item", status);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await student.GetAsync($"{Url}/{item.FoundItemId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var text = await response.Content.ReadAsStringAsync();
        Assert.Contains("NOT_FOUND", text);
        Assert.DoesNotContain("Secret Item", text);
    }

    [Fact]
    public async Task GetById_Officer_AnyStatus_Gets200_WithCreatedAt()
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: FoundItemStatus.Returned);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"{Url}/{item.FoundItemId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Returned", body.GetProperty("status").GetString());
        Assert.True(body.TryGetProperty("createdAt", out _));
    }

    [Fact]
    public async Task GetById_Missing_Gets404()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"{Url}/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task GetById_Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, $"{Url}/1");
    }
}
