using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;

namespace Laqeetha.Tests.Integration;

// LAQ-74: GET /health is open to everyone and returns only the status and the deployed commit.
public class HealthEndpointTests : IntegrationTestBase
{
    private const string Commit = "0123456789abcdef0123456789abcdef01234567";

    public HealthEndpointTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task DatabaseAnswers_Returns200_WithTheDeployedCommit()
    {
        await using var application = Factory.WithWebHostBuilder(
            builder => builder.UseSetting("RENDER_GIT_COMMIT", Commit));

        var response = await application.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await AssertBodyAsync(response, "Healthy", Commit);
    }

    [Fact]
    public async Task CommitNotSet_Returns200_WithUnknown()
    {
        var response = await Factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await AssertBodyAsync(response, "Healthy", "unknown");
    }

    [Fact]
    public async Task DatabaseDoesNotAnswer_Returns503_WithoutDetails()
    {
        // The same server, with a database that does not exist.
        var connection = new SqlConnectionStringBuilder(Factory.ConnectionString);
        connection.InitialCatalog += "_Missing";
        await using var application = Factory.WithWebHostBuilder(
            builder => builder.UseSetting("ConnectionStrings:DefaultConnection", connection.ConnectionString));

        var response = await application.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        await AssertBodyAsync(response, "Unhealthy", "unknown");
    }

    // Exactly two fields: no error text, server name or connection data can be in the answer.
    private static async Task AssertBodyAsync(HttpResponseMessage response, string status, string commit)
    {
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(new[] { "status", "commit" }, json.RootElement.EnumerateObject().Select(p => p.Name));
        Assert.Equal(status, json.RootElement.GetProperty("status").GetString());
        Assert.Equal(commit, json.RootElement.GetProperty("commit").GetString());
    }
}
