using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace Laqeetha.Tests.Integration;

// Gets an anti-forgery token for POST/PUT/DELETE requests in tests.
// The application sends the token in the page HTML (meta tag or hidden input) and sets the anti-forgery cookie;
// the test client keeps the cookie and sends the token back in the RequestVerificationToken header.
public static class AntiforgeryHelper
{
    public const string HeaderName = "RequestVerificationToken";

    // Loads a page and returns the token found in its HTML.
    public static async Task<string> GetTokenAsync(HttpClient client, string pageUrl = "/")
    {
        var html = await client.GetStringAsync(pageUrl);
        return ExtractToken(html)
            ?? throw new InvalidOperationException($"No anti-forgery token found in the HTML of '{pageUrl}'.");
    }

    // Finds <meta name="RequestVerificationToken" content="..."> or <input name="__RequestVerificationToken" value="...">.
    public static string? ExtractToken(string html)
    {
        var meta = Regex.Match(html, "<meta[^>]*name=\"RequestVerificationToken\"[^>]*content=\"([^\"]+)\"");
        if (meta.Success)
        {
            return meta.Groups[1].Value;
        }

        var input = Regex.Match(html, "<input[^>]*name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        if (input.Success)
        {
            return input.Groups[1].Value;
        }

        return null;
    }

    // Adds the token header to a request.
    public static void AddToken(HttpRequestMessage request, string token)
    {
        request.Headers.Add(HeaderName, token);
    }

    // Sends a POST with a JSON body (or no body) and a fresh anti-forgery token.
    // A fresh token is needed because the token belongs to the current user (it changes after login).
    public static Task<HttpResponseMessage> PostJsonAsync(HttpClient client, string url, object? body = null)
    {
        return SendJsonAsync(client, HttpMethod.Post, url, body);
    }

    // Sends a POST, PUT or DELETE with a JSON body (or no body) and a fresh anti-forgery token.
    public static async Task<HttpResponseMessage> SendJsonAsync(HttpClient client, HttpMethod method, string url, object? body = null)
    {
        var token = await GetTokenAsync(client);

        using var request = new HttpRequestMessage(method, url);
        if (body != null)
        {
            request.Content = JsonContent.Create(body);
        }

        AddToken(request, token);
        return await client.SendAsync(request);
    }
}
