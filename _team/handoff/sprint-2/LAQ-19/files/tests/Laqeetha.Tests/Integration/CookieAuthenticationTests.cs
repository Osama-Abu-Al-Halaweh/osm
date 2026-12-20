using System.Net;
using System.Text.Json;

namespace Laqeetha.Tests.Integration;

// TT-07: cookie authentication, anti-forgery and the 30-minute idle timeout.
public class CookieAuthenticationTests : IntegrationTestBase
{
    public CookieAuthenticationTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task ProtectedApi_WithoutCookie_Returns401Json_NotRedirect()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/api/test/protected");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Equal("UNAUTHENTICATED", await ReadCodeAsync(response));
    }

    [Fact]
    public async Task Post_WithoutAntiforgeryHeader_Returns400InvalidAntiforgeryToken()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        await AntiforgeryHelper.GetTokenAsync(client); // the anti-forgery cookie is set, but no header is sent

        var response = await client.PostAsync("/api/test/echo", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", await ReadCodeAsync(response));
    }

    [Fact]
    public async Task Post_WithAntiforgeryHeader_Succeeds()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var token = await AntiforgeryHelper.GetTokenAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/test/echo");
        AntiforgeryHelper.AddToken(request, token);
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SignIn_SetsHttpOnlySecureSessionCookie()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await SignInAsync(client, "student@test.ppu.edu");

        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("Laqeetha.Auth="));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expires", cookie, StringComparison.OrdinalIgnoreCase); // session cookie
    }

    [Fact]
    public async Task IdleTimeout_RequestAt29Minutes_SucceedsAndResetsTheWindow()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);
        await SignInAsync(client, "student@test.ppu.edu");

        Factory.Clock.Advance(TimeSpan.FromMinutes(29));
        var first = await client.GetAsync("/api/test/protected");

        // 58 minutes after login, but only 29 idle minutes since the last request.
        Factory.Clock.Advance(TimeSpan.FromMinutes(29));
        var second = await client.GetAsync("/api/test/protected");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }

    [Fact]
    public async Task IdleTimeout_RequestAfterJustOver30IdleMinutes_Returns401()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);
        await SignInAsync(client, "student@test.ppu.edu");

        Factory.Clock.Advance(TimeSpan.FromMinutes(30).Add(TimeSpan.FromSeconds(1)));
        var response = await client.GetAsync("/api/test/protected");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHENTICATED", await ReadCodeAsync(response));
    }

    private static async Task<HttpResponseMessage> SignInAsync(HttpClient client, string email)
    {
        var token = await AntiforgeryHelper.GetTokenAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/test/sign-in?email={Uri.EscapeDataString(email)}");
        AntiforgeryHelper.AddToken(request, token);

        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return response;
    }

    private static async Task<string?> ReadCodeAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("code").GetString();
    }
}
