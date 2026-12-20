using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Laqeetha.Tests.Integration;

// FR-07 / EP-06: GET /api/lost-reports/my.
public class MyLostReportsTests : IntegrationTestBase
{
    private const string Url = "/api/lost-reports/my";

    public MyLostReportsTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Student_SeesOnlyOwnReports_NewestFirst()
    {
        var sara = await TestUsers.CreateStudentAsync(Factory);
        var ali = await TestUsers.CreateStudentAsync(Factory, "ali@test.ppu.edu", "S1002");
        await TestLostReports.CreateAsync(Factory, sara.Id, "Old Wallet", createdAt: DateTime.UtcNow.AddDays(-2));
        await TestLostReports.CreateAsync(Factory, sara.Id, "New Phone", createdAt: DateTime.UtcNow.AddDays(-1));
        await TestLostReports.CreateAsync(Factory, ali.Id, "Ali Keys");
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, sara.Email!, TestUsers.Password);

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        var names = items.EnumerateArray().Select(i => i.GetProperty("itemName").GetString()).ToList();
        Assert.Equal(new[] { "New Phone", "Old Wallet" }, names);
        Assert.False(items[0].TryGetProperty("owner", out _));
    }

    [Fact]
    public async Task Student_WithoutReports_GetsAnEmptyList()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("items");
        Assert.Equal(0, items.GetArrayLength());
    }

    [Fact]
    public async Task Officer_Gets403()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, Url);
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, Url);
    }
}
