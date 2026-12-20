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
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/lost-reports/my")).StatusCode);

        await AntiforgeryHelper.PostJsonAsync(client, Url);
        var response = await client.GetAsync("/api/lost-reports/my");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHENTICATED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // US-04 AC-2: after logout, a protected page redirects to the login page.
    [Fact]
    public async Task AfterLogout_AProtectedPageRedirectsToLogin()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var page = await client.GetAsync("/FoundItems");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("src=\"/js/logout.js", await page.Content.ReadAsStringAsync());

        await AntiforgeryHelper.PostJsonAsync(client, Url);
        var response = await client.GetAsync("/FoundItems");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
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
