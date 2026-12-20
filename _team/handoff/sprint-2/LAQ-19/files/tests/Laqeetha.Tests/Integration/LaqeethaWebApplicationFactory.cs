using Laqeetha.Web.DataAccess.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Laqeetha.Tests.Integration;

// Starts the whole application in memory for integration tests, connected to a separate test database.
// The connection string comes from the environment variable ConnectionStrings__TestConnection
// (for example the docker compose SQL Server); no password is stored in the code.
public class LaqeethaWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string DefaultTestConnection =
        "Server=localhost;Database=LaqeethaTestDb;Trusted_Connection=True;TrustServerCertificate=True";

    public string ConnectionString { get; }

    // The clock used by the application during the tests.
    public TestTimeProvider Clock { get; } = new TestTimeProvider();

    public LaqeethaWebApplicationFactory()
    {
        ConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__TestConnection")
            ?? DefaultTestConnection;

        // Safety: the tests delete data, so never run them against a database that is not a test database.
        var databaseName = new SqlConnectionStringBuilder(ConnectionString).InitialCatalog;
        if (!databaseName.Contains("Test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"The test database name must contain 'Test' (current: '{databaseName}').");
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" is not Development, so Program.cs does not migrate or seed sample data.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Clock);

            // Adds the test-only endpoints (TestEndpointsController) of this test project.
            services.AddControllers().AddApplicationPart(typeof(LaqeethaWebApplicationFactory).Assembly);
        });
    }

    // Runs once before the first test: creates/updates the test database with the migrations.
    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        await db.Database.MigrateAsync();
    }

    // Deletes the rows that tests create, in foreign-key order (children before parents).
    // Roles and authorized officers come from the migration and are kept.
    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();

        await db.Notifications.ExecuteDeleteAsync();
        await db.Handovers.ExecuteDeleteAsync();
        await db.Claims.ExecuteDeleteAsync();
        await db.LostReports.ExecuteDeleteAsync();
        await db.FoundItems.ExecuteDeleteAsync();
        await db.UserTokens.ExecuteDeleteAsync();
        await db.UserLogins.ExecuteDeleteAsync();
        await db.UserClaims.ExecuteDeleteAsync();
        await db.UserRoles.ExecuteDeleteAsync();
        await db.Users.ExecuteDeleteAsync();
        await db.AuthorizedOfficers.ExecuteUpdateAsync(s => s.SetProperty(a => a.IsRegistered, false));

        // Every test starts at the real current time.
        Clock.SetUtcNow(DateTimeOffset.UtcNow);
    }

    Task IAsyncLifetime.DisposeAsync()
    {
        return Task.CompletedTask;
    }
}
