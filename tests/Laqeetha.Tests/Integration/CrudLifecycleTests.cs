using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Business.Services;

namespace Laqeetha.Tests.Integration;

// The whole life of one record through the real API: Create -> Read -> Update -> Read -> Delete -> Read (404).
// After each step the database is checked too, so the test proves that the API really saved the change.
public class CrudLifecycleTests : IntegrationTestBase
{
    public CrudLifecycleTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task LostReport_Student_CreateReadUpdateReadDeleteRead()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);
        var today = CampusDate.Today(Factory.Clock);
        var yesterday = today.AddDays(-1);

        // 1. Create -> 201, and the row is in the database.
        var created = await AntiforgeryHelper.PostJsonAsync(client, "/api/lost-reports", new
        {
            itemName = "Blue Umbrella",
            description = "Blue umbrella with a wooden handle.",
            location = "Library",
            dateLost = yesterday
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
        var url = $"/api/lost-reports/{id}";

        var saved = await TestLostReports.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal(student.Id, saved.OwnerId);
        Assert.Equal("Blue Umbrella", saved.ItemName);
        Assert.Equal("Blue umbrella with a wooden handle.", saved.Description);
        Assert.Equal("Library", saved.Location);
        Assert.Equal(yesterday, saved.DateLost);
        Assert.Equal("Open", saved.Status);

        // 2. Read -> 200 with the created values.
        await AssertGetReturnsAsync(client, url, "Blue Umbrella", "Blue umbrella with a wooden handle.", "Library", "dateLost", yesterday);

        // 3. Update -> 200, and the same row has the new values.
        var updated = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, url, new
        {
            itemName = "Navy Umbrella",
            description = "Navy umbrella, the handle is black.",
            location = "Cafeteria",
            dateLost = today
        });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        saved = await TestLostReports.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal(student.Id, saved.OwnerId);
        Assert.Equal("Navy Umbrella", saved.ItemName);
        Assert.Equal("Navy umbrella, the handle is black.", saved.Description);
        Assert.Equal("Cafeteria", saved.Location);
        Assert.Equal(today, saved.DateLost);
        Assert.Equal("Open", saved.Status);

        // 4. Read -> 200 with the new values.
        await AssertGetReturnsAsync(client, url, "Navy Umbrella", "Navy umbrella, the handle is black.", "Cafeteria", "dateLost", today);

        // 5. Delete -> 204, and the row is gone.
        var deleted = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, url);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Null(await TestLostReports.FindAsync(Factory, id));

        // 6. Read -> 404.
        await AssertGetReturns404Async(client, url);
    }

    [Fact]
    public async Task FoundItem_Officer_CreateReadUpdateReadDeleteRead()
    {
        var client = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var today = CampusDate.Today(Factory.Clock);
        var yesterday = today.AddDays(-1);

        // 1. Create -> 201, and the row is in the database.
        var created = await AntiforgeryHelper.PostJsonAsync(client, "/api/found-items", new
        {
            itemName = "Silver Watch",
            description = "Silver watch with a leather strap.",
            location = "Main gate",
            dateFound = yesterday
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
        var url = $"/api/found-items/{id}";

        var saved = await TestFoundItems.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal("Silver Watch", saved.ItemName);
        Assert.Equal("Silver watch with a leather strap.", saved.Description);
        Assert.Equal("Main gate", saved.Location);
        Assert.Equal(yesterday, saved.DateFound);
        Assert.Equal("Available", saved.Status);

        // 2. Read -> 200 with the created values.
        await AssertGetReturnsAsync(client, url, "Silver Watch", "Silver watch with a leather strap.", "Main gate", "dateFound", yesterday);

        // 3. Update -> 200, and the same row has the new values.
        var updated = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, url, new
        {
            itemName = "Gold Watch",
            description = "Gold watch with a metal strap.",
            location = "Exam hall",
            dateFound = today
        });
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        saved = await TestFoundItems.FindAsync(Factory, id);
        Assert.NotNull(saved);
        Assert.Equal("Gold Watch", saved.ItemName);
        Assert.Equal("Gold watch with a metal strap.", saved.Description);
        Assert.Equal("Exam hall", saved.Location);
        Assert.Equal(today, saved.DateFound);
        Assert.Equal("Available", saved.Status);

        // 4. Read -> 200 with the new values.
        await AssertGetReturnsAsync(client, url, "Gold Watch", "Gold watch with a metal strap.", "Exam hall", "dateFound", today);

        // 5. Delete -> 204, and the row is gone.
        var deleted = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, url);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Null(await TestFoundItems.FindAsync(Factory, id));

        // 6. Read -> 404.
        await AssertGetReturns404Async(client, url);
    }

    private static async Task AssertGetReturnsAsync(
        HttpClient client,
        string url,
        string itemName,
        string description,
        string location,
        string dateField,
        DateOnly date)
    {
        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(itemName, body.GetProperty("itemName").GetString());
        Assert.Equal(description, body.GetProperty("description").GetString());
        Assert.Equal(location, body.GetProperty("location").GetString());
        Assert.Equal(date.ToString("yyyy-MM-dd"), body.GetProperty(dateField).GetString());
    }

    private static async Task AssertGetReturns404Async(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("NOT_FOUND", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
