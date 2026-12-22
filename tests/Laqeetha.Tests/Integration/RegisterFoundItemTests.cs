using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;

namespace Laqeetha.Tests.Integration;

// FR-12 / EP-12: POST /api/found-items.
public class RegisterFoundItemTests : IntegrationTestBase
{
    private const string Url = "/api/found-items";

    public RegisterFoundItemTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private Dictionary<string, object?> ValidBody()
    {
        return new Dictionary<string, object?>
        {
            ["itemName"] = "Grey Laptop Bag",
            ["description"] = "Grey laptop bag.",
            ["location"] = "Engineering Building",
            ["dateFound"] = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        };
    }

    [Fact]
    public async Task Officer_Gets201_WithLocation_AndTheItemIsSavedAsAvailable()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(officer, Url, ValidBody());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetInt32();
        Assert.Equal($"/api/found-items/{id}", response.Headers.Location?.OriginalString);
        Assert.Equal("Available", body.GetProperty("status").GetString());
        Assert.Equal("Grey Laptop Bag", body.GetProperty("itemName").GetString());
        Assert.EndsWith("Z", body.GetProperty("createdAt").GetString());

        var saved = await TestFoundItems.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal("Available", saved.Status);
        Assert.Equal("Engineering Building", saved.Location);
        Assert.Equal(CampusDate.Today(Factory.Clock), saved.DateFound);
    }

    [Theory]
    [InlineData("itemName")]
    [InlineData("description")]
    [InlineData("location")]
    [InlineData("dateFound")]
    public async Task EmptyField_Gets400WithTheFieldError_AndNothingIsSaved(string field)
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var body = ValidBody();
        body[field] = field == "dateFound" ? null : "   ";

        var response = await AntiforgeryHelper.PostJsonAsync(officer, Url, body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field));
        Assert.Equal(0, await TestFoundItems.CountAsync(Factory));
    }

    [Fact]
    public async Task FutureDateFound_Gets400()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var body = ValidBody();
        body["dateFound"] = CampusDate.Today(Factory.Clock).AddDays(1).ToString("yyyy-MM-dd");

        var response = await AntiforgeryHelper.PostJsonAsync(officer, Url, body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("dateFound"));
    }

    [Fact]
    public async Task TooLongItemName_Gets400()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var body = ValidBody();
        body["itemName"] = new string('a', 101);

        var response = await AntiforgeryHelper.PostJsonAsync(officer, Url, body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("itemName"));
    }

    [Fact]
    public async Task Student_Gets403()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.PostAsJsonAsync(Url, ValidBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
