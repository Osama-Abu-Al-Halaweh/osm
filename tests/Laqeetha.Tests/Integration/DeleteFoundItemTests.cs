using System.Net;
using System.Net.Http.Json;
using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-14 / EP-16: DELETE /api/found-items/{id}.
// The Claim endpoints come in a later sprint, so these tests add Claim rows directly to the database.
public class DeleteFoundItemTests : IntegrationTestBase
{
    public DeleteFoundItemTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static string Url(int id) => $"/api/found-items/{id}";

    // Adds one claim in the given status. Approved and Rejected claims need a reviewer (CK_Claim_Review).
    private async Task AddClaimAsync(int foundItemId, string status)
    {
        var student = await TestUsers.CreateStudentAsync(Factory, $"claimant{foundItemId}@test.ppu.edu", $"C{foundItemId}");
        var isReviewed = status == ClaimStatus.Approved || status == ClaimStatus.Rejected;
        var reviewer = isReviewed ? await TestUsers.CreateOfficerAsync(Factory, "reviewer@test.ppu.edu", "EMP1001") : null;

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        db.Claims.Add(new Claim
        {
            FoundItemId = foundItemId,
            ClaimantId = student.Id,
            ProofDetails = "It has my initials inside.",
            Status = status,
            CreatedAt = DateTime.UtcNow,
            ReviewedById = reviewer?.Id,
            ReviewedAt = isReviewed ? DateTime.UtcNow : null
        });
        await db.SaveChangesAsync();
    }

    private async Task<int> CountClaimsAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Claims.CountAsync();
    }

    private static Task<HttpResponseMessage> DeleteAsync(HttpClient client, int id)
    {
        return AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Delete, Url(id));
    }

    [Fact]
    public async Task Officer_AvailableItemWithoutClaims_Gets204_AndTheItemIsDeleted()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await DeleteAsync(officer, item.FoundItemId);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
    }

    [Theory]
    [InlineData(ClaimStatus.Pending)]
    [InlineData(ClaimStatus.Approved)]
    [InlineData(ClaimStatus.Rejected)]
    [InlineData(ClaimStatus.Closed)]
    public async Task AvailableItemWithAClaim_Gets409HasClaims_AndItemAndClaimRemain(string claimStatus)
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        await AddClaimAsync(item.FoundItemId, claimStatus);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await DeleteAsync(officer, item.FoundItemId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_HAS_CLAIMS", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
        Assert.Equal(1, await CountClaimsAsync());
    }

    [Theory]
    [InlineData(FoundItemStatus.Reserved)]
    [InlineData(FoundItemStatus.Returned)]
    public async Task NotAvailableItem_Gets409NotAvailable_AndTheItemRemains(string status)
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: status);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await DeleteAsync(officer, item.FoundItemId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
    }

    // ITEM_NOT_AVAILABLE is checked before ITEM_HAS_CLAIMS.
    [Fact]
    public async Task ReservedItemWithAClaim_Gets409NotAvailable_AndItemAndClaimRemain()
    {
        var item = await TestFoundItems.CreateAsync(Factory, status: FoundItemStatus.Reserved);
        await AddClaimAsync(item.FoundItemId, ClaimStatus.Approved);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await DeleteAsync(officer, item.FoundItemId);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ITEM_NOT_AVAILABLE", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
        Assert.Equal(1, await CountClaimsAsync());
    }

    [Fact]
    public async Task Missing_Gets404()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await DeleteAsync(officer, 999999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Student_Gets403_AndTheItemRemains()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Delete, Url(item.FoundItemId));

        Assert.NotNull(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
    }

    [Fact]
    public async Task Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Delete, Url(1));
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Gets400()
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await officer.DeleteAsync(Url(item.FoundItemId));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
        Assert.NotNull(await TestFoundItems.FindAsync(Factory, item.FoundItemId));
    }
}
