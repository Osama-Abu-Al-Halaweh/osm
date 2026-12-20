using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Laqeetha.Tests.Integration;

// Creates an HttpClient that is logged in: it calls POST /api/auth/login (EP-03) with the anti-forgery token,
// and the client keeps the authentication cookie for the next requests.
public static class AuthenticationHelper
{
    public static HttpClient CreateClient(LaqeethaWebApplicationFactory factory)
    {
        // No automatic redirects (tests check 401/403 themselves); cookies are kept between requests.
        // HTTPS address: the authentication cookie is Secure, so it is only sent over HTTPS.
        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("https://localhost")
        });
    }

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(
        LaqeethaWebApplicationFactory factory,
        string email,
        string password)
    {
        var client = CreateClient(factory);
        var token = await AntiforgeryHelper.GetTokenAsync(client);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login");
        request.Content = JsonContent.Create(new { email, password });
        AntiforgeryHelper.AddToken(request, token);

        var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Login failed for '{email}': {(int)response.StatusCode} {body}");
        }

        return client;
    }

    // Creates the default test Student (TestUsers) and returns a client logged in as that Student.
    public static async Task<HttpClient> LoginAsStudentAsync(LaqeethaWebApplicationFactory factory)
    {
        var student = await TestUsers.CreateStudentAsync(factory);
        return await CreateAuthenticatedClientAsync(factory, student.Email!, TestUsers.Password);
    }

    // Creates the default test Security Officer (TestUsers) and returns a client logged in as that officer.
    public static async Task<HttpClient> LoginAsOfficerAsync(LaqeethaWebApplicationFactory factory)
    {
        var officer = await TestUsers.CreateOfficerAsync(factory);
        return await CreateAuthenticatedClientAsync(factory, officer.Email!, TestUsers.Password);
    }
}
