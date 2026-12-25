using System.Net;
using System.Text.Json;
using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// NFR-04: SQL text in a search filter or in the login email is only a value (EF Core sends it as a SQL parameter).
// It matches nothing, changes nothing in the database, and logs nobody in.
public class SqlInjectionTests : IntegrationTestBase
{
    private const string SqlText = PlainTextInputTests.SqlText;

    public SqlInjectionTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // EP-13: ' OR 1=1 -- as keyword or as location returns no item (no item contains that text),
    // for the officer (all statuses) and for the student (Available only). Tables and rows stay the same.
    [Theory]
    [InlineData("keyword")]
    [InlineData("location")]
    public async Task Search_WithSqlText_ReturnsNoItems_AndChangesNothing(string filter)
    {
        await TestFoundItems.CreateAsync(Factory, "Black Backpack");
        await TestFoundItems.CreateAsync(Factory, "Blue Scarf", location: "Cafeteria");
        await TestFoundItems.CreateAsync(Factory, "Silver Watch", FoundItemStatus.Reserved, "Gym");
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var before = await DatabaseSnapshotAsync();

        var url = $"/api/found-items?{filter}={Uri.EscapeDataString(SqlText)}";
        var officerItems = await ItemsAsync(officer, url);
        var studentItems = await ItemsAsync(student, url);

        Assert.Empty(officerItems);
        Assert.Empty(studentItems);
        Assert.Equal(before, await DatabaseSnapshotAsync());
    }

    // EP-03: SQL text as the email does not log anyone in.
    [Theory]
    [InlineData(SqlText)]
    [InlineData("student@test.ppu.edu' OR 1=1 --")]
    public async Task Login_WithSqlTextAsEmail_Gets401_AndNoOneIsLoggedIn(string email)
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, "/api/auth/login",
            new { email, password = TestUsers.Password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("INVALID_CREDENTIALS", (await ApiErrorReader.ReadAsync(response)).Code);
        var cookies = response.Headers.TryGetValues("Set-Cookie", out var values) ? values : Enumerable.Empty<string>();
        Assert.DoesNotContain(cookies, c => c.StartsWith("Laqeetha.Auth=", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/lost-reports/my")).StatusCode);
    }

    private static async Task<List<JsonElement>> ItemsAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("items").EnumerateArray().Select(e => e.Clone()).ToList();
    }

    // The table names, the number of rows in every table of the application, and every found item.
    private async Task<string> DatabaseSnapshotAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();

        // A fixed query with no values in it (nothing is built from strings).
        var tables = await db.Database
            .SqlQuery<string>($"SELECT TABLE_NAME AS [Value] FROM INFORMATION_SCHEMA.TABLES")
            .ToListAsync();

        var counts = new[]
        {
            await db.Users.CountAsync(),
            await db.Roles.CountAsync(),
            await db.UserRoles.CountAsync(),
            await db.AuthorizedOfficers.CountAsync(),
            await db.LostReports.CountAsync(),
            await db.FoundItems.CountAsync(),
            await db.Claims.CountAsync(),
            await db.Handovers.CountAsync(),
            await db.Notifications.CountAsync()
        };

        var items = await db.FoundItems
            .OrderBy(f => f.FoundItemId)
            .Select(f => f.FoundItemId + "|" + f.ItemName + "|" + f.Description + "|" + f.Location + "|" + f.Status)
            .ToListAsync();

        return string.Join(",", tables.OrderBy(t => t, StringComparer.Ordinal))
            + "\n" + string.Join(",", counts)
            + "\n" + string.Join("\n", items);
    }
}
