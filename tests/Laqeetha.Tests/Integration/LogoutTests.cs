using System.Net;

namespace Laqeetha.Tests.Integration;

// FR-04 / EP-04: POST /api/auth/logout.
public class LogoutTests : IntegrationTestBase
{
    private const string Url = "/api/auth/logout";

    public LogoutTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task LoggedIn_Returns204_AndClearsTheCookie()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "student@test.ppu.edu", TestUsers.Password);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("Laqeetha.Auth="));
        Assert.Contains("expires=Thu, 01 Jan 1970", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AfterLogout_TheSameClientGets401OnAProtectedEndpoint()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "student@test.ppu.edu", TestUsers.Password);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/test/protected")).StatusCode);

        await AntiforgeryHelper.PostJsonAsync(client, Url);
        var response = await client.GetAsync("/api/test/protected");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHENTICATED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task NotLoggedIn_Returns401()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHENTICATED", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
