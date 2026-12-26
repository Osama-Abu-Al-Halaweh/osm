using System.Net;
using Laqeetha.Web.DataAccess.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Laqeetha.Tests.Integration;

// LAQ-74: the keys that protect the login cookie are in the database, so a restarted application
// (here: a second instance) still accepts the cookies of the first one.
public class SharedLoginKeysTests : IntegrationTestBase
{
    private const string ProtectedUrl = "/api/lost-reports/my";

    public SharedLoginKeysTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task SecondInstance_WithTheSameDatabase_AcceptsTheCookie()
    {
        var cookie = await LoginAndGetCookieAsync();
        await using var secondInstance = Factory.WithWebHostBuilder(_ => { });

        Assert.Equal(HttpStatusCode.OK, await GetWithCookieAsync(secondInstance, cookie));
    }

    // Proves that the keys come from the database, and not from a folder that both instances share.
    [Fact]
    public async Task Instance_WithAnotherDatabase_RefusesTheCookie()
    {
        var cookie = await LoginAndGetCookieAsync();

        var connection = new SqlConnectionStringBuilder(Factory.ConnectionString);
        connection.InitialCatalog += "_OtherKeys";
        var options = new DbContextOptionsBuilder<LaqeethaDbContext>().UseSqlServer(connection.ConnectionString).Options;
        await using var otherDatabase = new LaqeethaDbContext(options);
        try
        {
            await otherDatabase.Database.MigrateAsync();
            await using var otherInstance = Factory.WithWebHostBuilder(
                builder => builder.UseSetting("ConnectionStrings:DefaultConnection", connection.ConnectionString));

            Assert.Equal(HttpStatusCode.Unauthorized, await GetWithCookieAsync(otherInstance, cookie));
        }
        finally
        {
            await otherDatabase.Database.EnsureDeletedAsync();
        }
    }

    // Logs in on the first instance and returns "Laqeetha.Auth=<value>".
    private async Task<string> LoginAndGetCookieAsync()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(
            AuthenticationHelper.CreateClient(Factory),
            "/api/auth/login",
            new { email = student.Email, password = TestUsers.Password });

        return response.Headers.GetValues("Set-Cookie")
            .Single(c => c.StartsWith("Laqeetha.Auth=", StringComparison.Ordinal))
            .Split(';')[0];
    }

    private static async Task<HttpStatusCode> GetWithCookieAsync(WebApplicationFactory<Program> application, string cookie)
    {
        var client = application.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false,
            BaseAddress = new Uri("https://localhost")
        });
        client.DefaultRequestHeaders.Add("Cookie", cookie);
        return (await client.GetAsync(ProtectedUrl)).StatusCode;
    }
}
