using System.Net;

namespace Laqeetha.Tests.Integration;

// Reusable access checks for every protected endpoint (FR-05):
// - anonymous caller   -> 401 UNAUTHENTICATED (a JSON response, never a redirect);
// - caller not allowed -> 403 FORBIDDEN.
// POST/PUT/DELETE requests are sent WITH a valid anti-forgery token, so the result shows the access rule only.
public static class AccessAssertions
{
    public static async Task AnonymousGets401Async(LaqeethaWebApplicationFactory factory, HttpMethod method, string url)
    {
        var client = AuthenticationHelper.CreateClient(factory);

        var response = await SendAsync(client, method, url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Equal("UNAUTHENTICATED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    // client: already logged in with a role that may not use the endpoint.
    public static async Task Gets403Async(HttpClient client, HttpMethod method, string url)
    {
        var response = await SendAsync(client, method, url);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Equal("FORBIDDEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string url)
    {
        if (method == HttpMethod.Get)
        {
            return await client.GetAsync(url);
        }

        var token = await AntiforgeryHelper.GetTokenAsync(client);
        using var request = new HttpRequestMessage(method, url)
        {
            Content = System.Net.Http.Json.JsonContent.Create(new { })
        };
        AntiforgeryHelper.AddToken(request, token);
        return await client.SendAsync(request);
    }
}
