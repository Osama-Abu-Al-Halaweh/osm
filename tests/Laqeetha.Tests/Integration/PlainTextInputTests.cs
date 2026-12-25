using System.Net;
using System.Text.Json;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// NFR-04: text that looks like SQL or HTML is only text. It is saved in the database exactly as it was sent,
// and the API returns it exactly as it was sent (compared after JSON parsing).
public class PlainTextInputTests : IntegrationTestBase
{
    public const string SqlText = "' OR 1=1 --";
    public const string ScriptText = "<script>alert(1)</script>";

    public PlainTextInputTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    // ---------- Lost Report: itemName, description, location (EP-05 create, EP-09 edit) ----------

    [Theory]
    [InlineData(SqlText)]
    [InlineData(ScriptText)]
    public async Task LostReport_CreateAndEdit_StoresAndReturnsTheTextExactly(string text)
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, student.Email!, TestUsers.Password);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var created = await AntiforgeryHelper.PostJsonAsync(client, "/api/lost-reports",
            new { itemName = text, description = text, location = text, dateLost = "2026-12-01" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await ReadJsonAsync(created)).GetProperty("id").GetInt32();
        await AssertLostReportAsync(client, officer, id, text);

        var edited = text + " 2";
        var put = await AntiforgeryHelper.SendJsonAsync(client, HttpMethod.Put, $"/api/lost-reports/{id}",
            new { itemName = edited, description = edited, location = edited, dateLost = "2026-12-01" });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        await AssertLostReportAsync(client, officer, id, edited);
    }

    // The database, EP-08 (owner and officer), EP-06 (the owner's list) and EP-07 (the officer's list).
    private async Task AssertLostReportAsync(HttpClient owner, HttpClient officer, int id, string text)
    {
        var saved = await TestLostReports.FindAsync(Factory, id);
        Assert.Equal(text, saved!.ItemName);
        Assert.Equal(text, saved.Description);
        Assert.Equal(text, saved.Location);

        AssertTextFields(await GetJsonAsync(owner, $"/api/lost-reports/{id}"), text);
        AssertTextFields(await GetJsonAsync(officer, $"/api/lost-reports/{id}"), text);
        AssertTextFields(SingleItem(await GetJsonAsync(owner, "/api/lost-reports/my")), text);
        AssertTextFields(SingleItem(await GetJsonAsync(officer, "/api/lost-reports")), text);
    }

    // ---------- Found Item: itemName, description, location (EP-12 create, EP-15 edit) ----------

    [Theory]
    [InlineData(SqlText)]
    [InlineData(ScriptText)]
    public async Task FoundItem_CreateAndEdit_StoresAndReturnsTheTextExactly(string text)
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var created = await AntiforgeryHelper.PostJsonAsync(officer, "/api/found-items",
            new { itemName = text, description = text, location = text, dateFound = "2026-12-01" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await ReadJsonAsync(created)).GetProperty("id").GetInt32();
        await AssertFoundItemAsync(officer, student, id, text);

        var edited = text + " 2";
        var put = await AntiforgeryHelper.SendJsonAsync(officer, HttpMethod.Put, $"/api/found-items/{id}",
            new { itemName = edited, description = edited, location = edited, dateFound = "2026-12-01" });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        await AssertFoundItemAsync(officer, student, id, edited);
    }

    // The database, EP-14 (officer and student) and EP-13 (officer and student lists).
    private async Task AssertFoundItemAsync(HttpClient officer, HttpClient student, int id, string text)
    {
        var saved = await TestFoundItems.FindAsync(Factory, id);
        Assert.Equal(text, saved!.ItemName);
        Assert.Equal(text, saved.Description);
        Assert.Equal(text, saved.Location);

        AssertTextFields(await GetJsonAsync(officer, $"/api/found-items/{id}"), text);
        AssertTextFields(await GetJsonAsync(student, $"/api/found-items/{id}"), text);
        AssertTextFields(SingleItem(await GetJsonAsync(officer, "/api/found-items")), text);
        AssertTextFields(SingleItem(await GetJsonAsync(student, "/api/found-items")), text);
    }

    // ---------- Claim: proofDetails (EP-17) ----------

    [Theory]
    [InlineData(SqlText)]
    [InlineData(ScriptText)]
    public async Task Claim_ProofDetails_StoredAndReturnedExactly(string text)
    {
        var item = await TestFoundItems.CreateAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var created = await AntiforgeryHelper.PostJsonAsync(student, "/api/claims",
            new { foundItemId = item.FoundItemId, proofDetails = text });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await ReadJsonAsync(created)).GetProperty("id").GetInt32();

        Assert.Equal(text, Assert.Single(await TestClaims.AllAsync(Factory)).ProofDetails);
        Assert.Equal(text, (await GetJsonAsync(student, $"/api/claims/{id}")).GetProperty("proofDetails").GetString());
        Assert.Equal(text, (await GetJsonAsync(officer, $"/api/claims/{id}")).GetProperty("proofDetails").GetString());
        Assert.Equal(text, SingleItem(await GetJsonAsync(student, "/api/claims/my")).GetProperty("proofDetails").GetString());
        Assert.Equal(text, SingleItem(await GetJsonAsync(officer, "/api/claims")).GetProperty("proofDetails").GetString());
    }

    // ---------- Registration: firstName and lastName (EP-01, EP-02) ----------

    [Theory]
    [InlineData(SqlText)]
    [InlineData(ScriptText)]
    public async Task StudentRegistration_Names_StoredAndReturnedExactly(string text)
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/student",
            new { firstName = text, lastName = text, studentId = "S7001", email = "names@test.ppu.edu", password = "Pass1234" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var user = Assert.Single(await UsersAsync());
        Assert.Equal(text, user.FirstName);
        Assert.Equal(text, user.LastName);

        // The login response (EP-03) returns the names.
        var login = await AntiforgeryHelper.PostJsonAsync(AuthenticationHelper.CreateClient(Factory), "/api/auth/login",
            new { email = "names@test.ppu.edu", password = "Pass1234" });
        var loginJson = await ReadJsonAsync(login);
        Assert.Equal(text, loginJson.GetProperty("firstName").GetString());
        Assert.Equal(text, loginJson.GetProperty("lastName").GetString());

        // The officer sees the claimant's names on a claim (EP-20).
        var item = await TestFoundItems.CreateAsync(Factory);
        var claim = await TestClaims.CreateAsync(Factory, item.FoundItemId, user.Id);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var claimant = (await GetJsonAsync(officer, $"/api/claims/{claim.ClaimId}")).GetProperty("claimant");
        Assert.Equal(text, claimant.GetProperty("firstName").GetString());
        Assert.Equal(text, claimant.GetProperty("lastName").GetString());
    }

    [Theory]
    [InlineData(SqlText)]
    [InlineData(ScriptText)]
    public async Task OfficerRegistration_Names_StoredAndReturnedExactly(string text)
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/officer",
            new { firstName = text, lastName = text, email = "officer.names@test.ppu.edu", employeeNumber = "EMP1001", password = "Pass1234" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var user = Assert.Single(await UsersAsync());
        Assert.Equal(text, user.FirstName);
        Assert.Equal(text, user.LastName);

        var login = await AntiforgeryHelper.PostJsonAsync(AuthenticationHelper.CreateClient(Factory), "/api/auth/login",
            new { email = "officer.names@test.ppu.edu", password = "Pass1234" });
        var loginJson = await ReadJsonAsync(login);
        Assert.Equal(text, loginJson.GetProperty("firstName").GetString());
        Assert.Equal(text, loginJson.GetProperty("lastName").GetString());
    }

    // ---------- Registration: studentId and employeeNumber (at most 20 characters) ----------

    // The SQL text has 11 characters, so it is a valid Student ID: it is saved and returned as text.
    [Fact]
    public async Task StudentId_SqlText_StoredAndReturnedExactly()
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/student",
            new { firstName = "Sara", lastName = "Haddad", studentId = SqlText, email = "sql.id@test.ppu.edu", password = "Pass1234" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var user = Assert.Single(await UsersAsync());
        Assert.Equal(SqlText, user.StudentId);

        // The officer's list of Lost Reports shows the owner's Student ID (EP-07).
        await TestLostReports.CreateAsync(Factory, user.Id);
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var owner = SingleItem(await GetJsonAsync(officer, "/api/lost-reports")).GetProperty("owner");
        Assert.Equal(SqlText, owner.GetProperty("studentId").GetString());
    }

    // The script text has 25 characters: longer than the 20-character limit, so it is refused.
    [Fact]
    public async Task StudentId_ScriptText_Gets400OnStudentId_AndNoUserIsCreated()
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/student",
            new { firstName = "Sara", lastName = "Haddad", studentId = ScriptText, email = "script.id@test.ppu.edu", password = "Pass1234" });

        await AssertValidationFailedOnAsync(response, "studentId");
        Assert.Empty(await UsersAsync());
    }

    // The SQL text is not an authorized Employee Number: the normal generic REGISTRATION_REJECTED answer.
    [Fact]
    public async Task EmployeeNumber_SqlText_GetsRegistrationRejected_AndNoUserIsCreated()
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/officer",
            new { firstName = "Omar", lastName = "Saleh", email = "sql.emp@test.ppu.edu", employeeNumber = SqlText, password = "Pass1234" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("REGISTRATION_REJECTED", error.Code);
        Assert.Equal(AuthService.RegistrationRejectedMessage, error.Message);
        Assert.Null(error.Errors);
        Assert.Empty(await UsersAsync());
        Assert.False(await AnyEmployeeNumberRegisteredAsync());
    }

    [Fact]
    public async Task EmployeeNumber_ScriptText_Gets400OnEmployeeNumber_AndNoUserIsCreated()
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, "/api/auth/register/officer",
            new { firstName = "Omar", lastName = "Saleh", email = "script.emp@test.ppu.edu", employeeNumber = ScriptText, password = "Pass1234" });

        await AssertValidationFailedOnAsync(response, "employeeNumber");
        Assert.Empty(await UsersAsync());
        Assert.False(await AnyEmployeeNumberRegisteredAsync());
    }

    // ---------- Registration: email ----------

    // Neither text has an @, so the email check refuses it before anything is saved.
    [Theory]
    [InlineData("/api/auth/register/student", SqlText)]
    [InlineData("/api/auth/register/student", ScriptText)]
    [InlineData("/api/auth/register/officer", SqlText)]
    [InlineData("/api/auth/register/officer", ScriptText)]
    public async Task Email_SqlOrScriptText_Gets400OnEmail_AndNoUserIsCreated(string url, string text)
    {
        var anonymous = AuthenticationHelper.CreateClient(Factory);
        var response = await AntiforgeryHelper.PostJsonAsync(anonymous, url, new
        {
            firstName = "Sara",
            lastName = "Haddad",
            studentId = "S7002",
            employeeNumber = "EMP1001",
            email = text,
            password = "Pass1234"
        });

        await AssertValidationFailedOnAsync(response, "email");
        Assert.Empty(await UsersAsync());
        Assert.False(await AnyEmployeeNumberRegisteredAsync());
    }

    // ---------- Helpers ----------

    private static void AssertTextFields(JsonElement json, string text)
    {
        Assert.Equal(text, json.GetProperty("itemName").GetString());
        Assert.Equal(text, json.GetProperty("description").GetString());
        Assert.Equal(text, json.GetProperty("location").GetString());
    }

    private static async Task AssertValidationFailedOnAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field), $"No error on '{field}'.");
    }

    private static JsonElement SingleItem(JsonElement list)
    {
        return Assert.Single(list.GetProperty("items").EnumerateArray().ToList());
    }

    private static async Task<JsonElement> GetJsonAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadJsonAsync(response);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.Clone();
    }

    // Users created through the API (the default test officer from LoginAsOfficerAsync is not counted).
    private async Task<List<User>> UsersAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.Users.Where(u => u.Email != "officer@test.ppu.edu").ToListAsync();
    }

    private async Task<bool> AnyEmployeeNumberRegisteredAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        return await db.AuthorizedOfficers.AnyAsync(a => a.IsRegistered);
    }
}
