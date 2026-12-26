using System.Net;
using Laqeetha.Web.DataAccess.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// LAQ-72: the setting Database:MigrateOnStartup outside Development.
// The application starts in Production with its own new database, which is deleted after each test.
public class MigrateOnStartupTests : IntegrationTestBase
{
    public MigrateOnStartupTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task True_AppliesTheMigrations_WithoutSampleData()
    {
        var connectionString = NewDatabase("True");
        try
        {
            await using var application = CreateProductionApplication(connectionString, "true");

            Assert.Equal(HttpStatusCode.OK, await GetStatusAsync(application, "/"));

            using var scope = application.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal(2, await db.Roles.CountAsync());                // part of the migration
            Assert.Equal(4, await db.AuthorizedOfficers.CountAsync());   // part of the migration
            Assert.False(await db.FoundItems.AnyAsync());                // sample data: Development only
        }
        finally
        {
            await DeleteDatabaseAsync(connectionString);
        }
    }

    // null = the setting is not given, so the default in appsettings.json is used.
    [Theory]
    [InlineData("false")]
    [InlineData(null)]
    public async Task FalseOrNotSet_StartsWithoutTouchingTheDatabase(string? value)
    {
        var connectionString = NewDatabase("False");
        try
        {
            await using var application = CreateProductionApplication(connectionString, value);

            // 503 from /health = the application is running and there is no database. (The home page needs
            // the database: the keys of its anti-forgery token are stored there.)
            Assert.Equal(HttpStatusCode.ServiceUnavailable, await GetStatusAsync(application, "/health"));
            Assert.False(await DatabaseExistsAsync(connectionString));
        }
        finally
        {
            await DeleteDatabaseAsync(connectionString);
        }
    }

    private WebApplicationFactory<Program> CreateProductionApplication(string connectionString, string? migrateOnStartup)
    {
        return Factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
            if (migrateOnStartup != null)
            {
                builder.UseSetting("Database:MigrateOnStartup", migrateOnStartup);
            }
        });
    }

    private static async Task<HttpStatusCode> GetStatusAsync(WebApplicationFactory<Program> application, string path)
    {
        // HTTPS address, because the application redirects HTTP to HTTPS outside Development.
        var client = application.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        return (await client.GetAsync(path)).StatusCode;
    }

    // The same server as the other tests, with a separate database name (it still contains "Test").
    private string NewDatabase(string suffix)
    {
        var builder = new SqlConnectionStringBuilder(Factory.ConnectionString);
        builder.InitialCatalog += "_MigrateOnStartup" + suffix;
        return builder.ConnectionString;
    }

    private static async Task<bool> DatabaseExistsAsync(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        builder.InitialCatalog = "master";

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @name", connection);
        command.Parameters.AddWithValue("@name", databaseName);
        return (int)(await command.ExecuteScalarAsync())! > 0;
    }

    private static async Task DeleteDatabaseAsync(string connectionString)
    {
        var options = new DbContextOptionsBuilder<LaqeethaDbContext>().UseSqlServer(connectionString).Options;
        await using var db = new LaqeethaDbContext(options);
        await db.Database.EnsureDeletedAsync();
    }
}
