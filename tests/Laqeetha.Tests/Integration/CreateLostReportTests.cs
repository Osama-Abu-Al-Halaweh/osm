using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-06 / EP-05: POST /api/lost-reports.
public class CreateLostReportTests : IntegrationTestBase
{
    private const string Url = "/api/lost-reports";

    public CreateLostReportTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private object ValidBody()
    {
        return new
        {
            itemName = "Blue Umbrella",
            description = "Blue umbrella with a wooden handle.",
            location = "Library",
            dateLost = CampusDate.Today(Factory.Clock).AddDays(-1).ToString("yyyy-MM-dd")
        };
    }

    [Fact]
    public async Task Student_Gets201_WithLocation_StatusOpen_AndIsTheOwner()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);

        // The body tries to choose another owner: it is ignored, the owner always comes from the cookie.
        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, new
        {
            itemName = "Blue Umbrella",
            description = "Blue umbrella with a wooden handle.",
            location = "Library",
            dateLost = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd"),
            ownerId = 999999
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetInt32();
        Assert.Equal($"/api/lost-reports/{id}", response.Headers.Location?.OriginalString);
        Assert.Equal("Open", body.GetProperty("status").GetString());
        Assert.Equal("Blue Umbrella", body.GetProperty("itemName").GetString());
        Assert.EndsWith("Z", body.GetProperty("createdAt").GetString());
        Assert.False(body.TryGetProperty("owner", out _));

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        var saved = await db.LostReports.SingleAsync(r => r.LostReportId == id);
        Assert.Equal(student.Id, saved.OwnerId);
    }

    [Theory]
    [InlineData("itemName")]
    [InlineData("description")]
    [InlineData("location")]
    [InlineData("dateLost")]
    public async Task EmptyField_Gets400WithTheFieldError(string field)
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var body = new Dictionary<string, object?>
        {
            ["itemName"] = "Blue Umbrella",
            ["description"] = "Blue umbrella with a wooden handle.",
            ["location"] = "Library",
            ["dateLost"] = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        };
        body[field] = field == "dateLost" ? null : "   ";

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field));
    }

    [Fact]
    public async Task TooLongItemName_Gets400()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, new
        {
            itemName = new string('a', 101),
            description = "Too long name.",
            location = "Library",
            dateLost = CampusDate.Today(Factory.Clock).ToString("yyyy-MM-dd")
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("itemName"));
    }

    [Fact]
    public async Task FutureDate_Gets400()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, new
        {
            itemName = "Blue Umbrella",
            description = "Blue umbrella with a wooden handle.",
            location = "Library",
            dateLost = CampusDate.Today(Factory.Clock).AddDays(1).ToString("yyyy-MM-dd")
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("dateLost"));
    }

    [Fact]
    public async Task Officer_Gets403()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, Url);
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await client.PostAsJsonAsync(Url, ValidBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // Check order (API-D2): anti-forgery (400) comes before the role check (403).
    [Fact]
    public async Task Officer_WithoutAntiforgeryToken_Gets400NotForbidden()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.PostAsJsonAsync(Url, ValidBody());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
