using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Tests.Integration;

// FR-18: EP-19 GET /api/claims?status= (Officers only) and the Officer view of EP-20 GET /api/claims/{id}.
public class ClaimsReviewApiTests : IntegrationTestBase
{
    public ClaimsReviewApiTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private class ClaimantBody
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StudentId { get; set; }
    }

    private class ClaimBody
    {
        public int Id { get; set; }
        public string? ItemName { get; set; }
        public string? ClaimStatus { get; set; }
        public string? ItemStatus { get; set; }
        public string? ProofDetails { get; set; }
        public ClaimantBody? Claimant { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    private class ClaimList
    {
        public List<ClaimBody> Items { get; set; } = new();
    }

    // One claim in each status, by two Students, newest last.
    private async Task SeedClaimsAsync()
    {
        var sara = await TestUsers.CreateStudentAsync(Factory, "sara@test.ppu.edu", "S1001");
        var omar = await TestUsers.CreateStudentAsync(Factory, "omar@test.ppu.edu", "S2002");
        var reviewer = await TestUsers.CreateOfficerAsync(Factory, "reviewer@test.ppu.edu", "EMP1001");
        var backpack = await TestFoundItems.CreateAsync(Factory, "Black Backpack");
        var watch = await TestFoundItems.CreateAsync(Factory, "Silver Watch", FoundItemStatus.Reserved);
        var now = DateTime.UtcNow;
        await TestClaims.CreateAsync(Factory, watch.FoundItemId, sara.Id, ClaimStatus.Approved, reviewer.Id, createdAt: now.AddDays(-4));
        await TestClaims.CreateAsync(Factory, watch.FoundItemId, omar.Id, ClaimStatus.Closed, createdAt: now.AddDays(-3));
        await TestClaims.CreateAsync(Factory, backpack.FoundItemId, sara.Id, ClaimStatus.Rejected, reviewer.Id, createdAt: now.AddDays(-2));
        await TestClaims.CreateAsync(Factory, backpack.FoundItemId, omar.Id, ClaimStatus.Pending, proofDetails: "Red keychain inside.", createdAt: now.AddDays(-1));
    }

    [Fact]
    public async Task Officer_GetsEveryClaim_NewestFirst_WithTheClaimantNameAndStudentId()
    {
        await SeedClaimsAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/api/claims");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await response.Content.ReadFromJsonAsync<ClaimList>())!.Items;
        Assert.Equal(new[] { "Pending", "Rejected", "Closed", "Approved" }, items.Select(i => i.ClaimStatus));
        Assert.Equal("Red keychain inside.", items[0].ProofDetails);
        Assert.Equal("Black Backpack", items[0].ItemName);
        Assert.Equal("S2002", items[0].Claimant!.StudentId);
        Assert.Equal("Sara", items[1].Claimant!.FirstName);
        Assert.Equal("Haddad", items[1].Claimant!.LastName);
        Assert.Equal("Reserved", items[3].ItemStatus);
        Assert.NotNull(items[3].ReviewedAt);
        Assert.Null(items[0].ReviewedAt);
    }

    [Theory]
    [InlineData("Pending")]
    [InlineData("Approved")]
    [InlineData("Rejected")]
    [InlineData("Closed")]
    public async Task StatusFilter_ReturnsOnlyThatStatus(string status)
    {
        await SeedClaimsAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"/api/claims?status={status}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single((await response.Content.ReadFromJsonAsync<ClaimList>())!.Items);
        Assert.Equal(status, item.ClaimStatus);
    }

    [Fact]
    public async Task EmptyStatus_ReturnsEveryClaim()
    {
        await SeedClaimsAsync();
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/api/claims?status=");

        Assert.Equal(4, (await response.Content.ReadFromJsonAsync<ClaimList>())!.Items.Count);
    }

    [Theory]
    [InlineData("Unknown")]
    [InlineData("pending")]
    public async Task UnknownStatus_Gets400NextToTheStatusField(string status)
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"/api/claims?status={status}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("status"));
    }

    [Fact]
    public async Task NoClaims_Gets200WithAnEmptyList()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync("/api/claims");

        Assert.Equal("{\"items\":[]}", await response.Content.ReadAsStringAsync());
    }

    // EP-20 for an Officer: proof details, the item and the claimant's name and Student ID.
    [Fact]
    public async Task ById_Officer_GetsProofItemAndClaimant()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id, proofDetails: "Blue keychain on the zip.");
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.GetAsync($"/api/claims/{claim.ClaimId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal("Blue keychain on the zip.", root.GetProperty("proofDetails").GetString());
        Assert.Equal(item.FoundItemId, root.GetProperty("foundItemId").GetInt32());
        Assert.Equal("Black Backpack", root.GetProperty("itemName").GetString());
        Assert.Equal("Available", root.GetProperty("itemStatus").GetString());
        var claimant = root.GetProperty("claimant");
        Assert.Equal("Sara", claimant.GetProperty("firstName").GetString());
        Assert.Equal("Haddad", claimant.GetProperty("lastName").GetString());
        Assert.Equal("S1001", claimant.GetProperty("studentId").GetString());
    }

    // The Student view of EP-20 never has the Officer fields.
    [Fact]
    public async Task ById_OwnerStudent_GetsNoClaimantField()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, student.Id);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);

        var body = await client.GetStringAsync($"/api/claims/{claim.ClaimId}");

        Assert.DoesNotContain("claimant", body);
        Assert.DoesNotContain("reviewedAt", body);
    }

    [Fact]
    public async Task Student_Gets403()
    {
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Get, "/api/claims");
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, "/api/claims");
    }
}
