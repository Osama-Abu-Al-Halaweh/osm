using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-17: EP-18 GET /api/claims/my and EP-20 GET /api/claims/{id}.
public class MyClaimsTests : IntegrationTestBase
{
    public MyClaimsTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private class ClaimBody
    {
        public int Id { get; set; }
        public int FoundItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ClaimStatus { get; set; }
        public string? ItemStatus { get; set; }
        public string? ProofDetails { get; set; }
    }

    private class ClaimList
    {
        public List<ClaimBody> Items { get; set; } = new();
    }

    private async Task<(User Student, HttpClient Client)> LoginStudentAsync(
        string email = "student@test.ppu.edu", string studentId = "S1001")
    {
        var student = await TestUsers.CreateStudentAsync(Factory, email, studentId);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, email, TestUsers.Password);
        return (student, client);
    }

    // AC: only the caller's claims, newest first, with the item name, the claim status and the item's CURRENT status
    // (Reserved and Returned items still show their name and status).
    [Fact]
    public async Task My_ReturnsOnlyTheCallersClaims_NewestFirst_WithTheCurrentItemStatus()
    {
        var (student, client) = await LoginStudentAsync();
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S2002");
        var officer = await TestUsers.CreateOfficerAsync(Factory);
        var available = await TestFoundItems.CreateAsync(Factory, "Black Backpack");
        var reserved = await TestFoundItems.CreateAsync(Factory, "Silver Watch", FoundItemStatus.Reserved);
        var returned = await TestFoundItems.CreateAsync(Factory, "Calculator", FoundItemStatus.Returned);
        var now = DateTime.UtcNow;
        await TestClaims.CreateAsync(Factory, returned.FoundItemId, student.Id, ClaimStatus.Approved, officer.Id, createdAt: now.AddDays(-3));
        await TestClaims.CreateAsync(Factory, reserved.FoundItemId, student.Id, ClaimStatus.Approved, officer.Id, createdAt: now.AddDays(-2));
        await TestClaims.CreateAsync(Factory, available.FoundItemId, student.Id, createdAt: now.AddDays(-1));
        await TestClaims.CreateAsync(Factory, available.FoundItemId, other.Id, createdAt: now);

        var response = await client.GetAsync("/api/claims/my");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await response.Content.ReadFromJsonAsync<ClaimList>())!.Items;
        Assert.Equal(new[] { "Black Backpack", "Silver Watch", "Calculator" }, items.Select(i => i.ItemName));
        Assert.Equal(new[] { "Pending", "Approved", "Approved" }, items.Select(i => i.ClaimStatus));
        Assert.Equal(new[] { "Available", "Reserved", "Returned" }, items.Select(i => i.ItemStatus));
    }

    [Fact]
    public async Task My_NoClaims_Gets200WithAnEmptyList()
    {
        var (_, client) = await LoginStudentAsync();

        var response = await client.GetAsync("/api/claims/my");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"items\":[]}", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task My_Officer_Gets403()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, "/api/claims/my");
    }

    [Theory]
    [InlineData("/api/claims/my")]
    [InlineData("/api/claims/1")]
    public async Task Anonymous_Gets401(string url)
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, url);
    }

    [Fact]
    public async Task ById_Owner_Gets200WithTheStudentShape()
    {
        var (student, client) = await LoginStudentAsync();
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id, proofDetails: "Initials S.H. inside.");

        var response = await client.GetAsync($"/api/claims/{claim.ClaimId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(
            new[] { "claimStatus", "createdAt", "foundItemId", "id", "itemName", "itemStatus", "proofDetails" },
            json.RootElement.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal("Initials S.H. inside.", json.RootElement.GetProperty("proofDetails").GetString());
    }

    // AC: another Student's claim -> 403 and no claim data.
    [Fact]
    public async Task ById_AnotherStudentsClaim_Gets403WithNoData()
    {
        var other = await TestUsers.CreateStudentAsync(Factory, "other@test.ppu.edu", "S2002");
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, other.Id, proofDetails: "Secret proof text.");
        var (_, client) = await LoginStudentAsync();

        var response = await client.GetAsync($"/api/claims/{claim.ClaimId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("FORBIDDEN", body);
        Assert.DoesNotContain("Secret proof text.", body);
        Assert.DoesNotContain("Black Backpack", body);
    }

    [Fact]
    public async Task ById_Missing_Gets404()
    {
        var (_, client) = await LoginStudentAsync();

        var response = await client.GetAsync("/api/claims/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Officers can read EP-20 (used by FR-18).
    [Fact]
    public async Task ById_Officer_Gets200()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"/api/claims/{claim.ClaimId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = (await response.Content.ReadFromJsonAsync<ClaimBody>())!;
        Assert.Equal(claim.ClaimId, body.Id);
        Assert.Equal("Black Backpack", body.ItemName);
    }
}
