using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-13 / EP-15: PUT /api/found-items/{id}.
public class EditFoundItemTests : IntegrationTestBase
{
    public EditFoundItemTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int id) => $"/api/found-items/{id}";

    private object ValidBody(string itemName = "Silver Watch")
    {
        return new
        {
            itemName,
            description = "Silver watch.",
            location = "Sports Hall",
            dateFound = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        };
    }

    [Fact]
    public async Task Officer_AvailableItem_Gets200_AndTheItemIsUpdated()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(item.FoundItemId), ValidBody());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Silver Watch", body.GetProperty("itemName").GetString());
        Assert.Equal("Available", body.GetProperty("status").GetString());
        var saved = await TestFoundItems.FindAsync(Factory, item.FoundItemId);
        Assert.Equal("Silver Watch", saved!.ItemName);
        Assert.Equal("Sports Hall", saved.Location);
        Assert.Equal(FoundItemStatus.Available, saved.Status);
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task NotAvailableItem_Gets409_AndTheItemIsUnchanged(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: status);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(item.FoundItemId), ValidBody());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        var saved = await TestFoundItems.FindAsync(Factory, item.FoundItemId);
        Assert.Equal(item.ItemName, saved!.ItemName);
        Assert.Equal(item.Location, saved.Location);
        Assert.Equal(status, saved.Status);
    }

    [Fact]
    public async Task InvalidBody_Gets400_AndTheItemIsUnchanged()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(item.FoundItemId), new
        {
            itemName = " ",
            description = "Silver watch.",
            location = "Sports Hall",
            dateFound = CampusDate.Today(Factory.Clock).AddDays(1).ToString("yyyy-MM-dd")
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("itemName"));
        Assert.True(error.Errors.ContainsKey("dateFound"));
        Assert.Equal(item.ItemName, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.ItemName);
    }

    [Fact]
    public async Task Missing_Gets404()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(999999), ValidBody());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Student_Gets403_AndNothingChanges()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Put, Url(item.FoundItemId));

        Assert.Equal(item.ItemName, (await TestFoundItems.FindAsync(Factory, item.FoundItemId))!.ItemName);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Put, Url(1));
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.PutAsJsonAsync(Url(item.FoundItemId), ValidBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // Check order (API-D2): 404 -> validation 400 -> business rule 409.
    [Fact]
    public async Task CheckOrder_IsFollowed()
    {
        var reserved = await TestFoundItems.CreateAsync(Factory, status: FoundItemStatus.Reserved);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var invalid = ValidBody(itemName: "");

        var missing = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(999999), invalid);
        var invalidOnReserved = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, Url(reserved.FoundItemId), invalid);

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidOnReserved.StatusCode);
    }
}
