using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Laqeetha.Tests.Integration;

// LAQ-74: the host ends HTTPS and forwards plain HTTP with the header X-Forwarded-Proto.
// The setting ASPNETCORE_FORWARDEDHEADERS_ENABLED=true is enough for the application to trust it.
public class ForwardedHeadersTests : IntegrationTestBase
{
    public ForwardedHeadersTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task HttpsHeader_IsTreatedAsHttps_NoRedirect()
    {
        // With a known HTTPS port, a request that is not HTTPS is redirected. The header prevents it.
        await using var application = CreateApplication(httpsPort: "443");

        var withoutHeader = await GetHomePageAsync(application, forwardedProto: null);
        var withHeader = await GetHomePageAsync(application, forwardedProto: "https");

        Assert.Equal(HttpStatusCode.TemporaryRedirect, withoutHeader.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withHeader.StatusCode);
        Assert.True(withHeader.Headers.Contains("Strict-Transport-Security")); // sent on HTTPS requests only
    }

    // The internal requests of the host have no header. They are answered, not redirected
    // (the log then shows "Failed to determine the https port for redirect", which is harmless).
    [Fact]
    public async Task NoHeader_AndNoHttpsPort_IsAnsweredWithoutARedirect()
    {
        await using var application = CreateApplication(httpsPort: null);

        var response = await GetHomePageAsync(application, forwardedProto: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }

    private WebApplicationFactory<Program> CreateApplication(string? httpsPort)
    {
        return Factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("FORWARDEDHEADERS_ENABLED", "true"); // ASPNETCORE_FORWARDEDHEADERS_ENABLED
            if (httpsPort != null)
            {
                builder.UseSetting("https_port", httpsPort);
            }
        });
    }

    private static async Task<HttpResponseMessage> GetHomePageAsync(
        WebApplicationFactory<Program> application,
        string? forwardedProto)
    {
        // Plain HTTP, like the requests that the host sends to the container. HSTS is never sent for "localhost".
        var client = application.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("http://laqeetha.test")
        });
        if (forwardedProto != null)
        {
            client.DefaultRequestHeaders.Add("X-Forwarded-Proto", forwardedProto);
        }

        return await client.GetAsync("/");
    }
}
