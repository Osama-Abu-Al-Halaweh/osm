using System.Net;
using System.Net.Http.Json;
using Laqeetha.Web.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-01 / EP-01: POST /api/auth/register/student.
public class RegisterStudentTests : IntegrationTestBase
{
    private const string Url = "/api/auth/register/student";

    public RegisterStudentTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static Dictionary<string, string> ValidRequest()
    {
        return new Dictionary<string, string>
        {
            ["firstName"] = "Sara",
            ["lastName"] = "Haddad",
            ["studentId"] = "S2001",
            ["email"] = "sara@test.ppu.edu",
            ["password"] = "Pass1234"
        };
    }

    [Fact]
    public async Task ValidRequest_Returns201_WithUserIdAndRole_AndDoesNotLogIn()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.Equal("Student", body!["role"].ToString());
        Assert.True(int.Parse(body["userId"].ToString()!) > 0);

        // No automatic login (API-D10): no authentication cookie, and a protected endpoint still returns 401.
        Assert.False(response.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith("Laqeetha.Auth=")));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/lost-reports/my")).StatusCode);

        // Stored with the Student role, no Employee Number, and the password only as a hash.
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        var user = await db.Users.SingleAsync(u => u.Email == "sara@test.ppu.edu");
        Assert.Equal("sara@test.ppu.edu", user.UserName);
        Assert.Null(user.EmployeeNumber);
        Assert.NotEqual("Pass1234", user.PasswordHash);
        var roleName = await db.UserRoles.Where(ur => ur.UserId == user.Id)
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).SingleAsync();
        Assert.Equal("Student", roleName);
    }

    // BR-02: the role comes from the registration form that was used. Nobody can choose another role in the request,
    // and no endpoint changes a role later (AccessMatrixCompletenessTests lists every endpoint).
    [Fact]
    public async Task RoleInTheRequest_IsIgnored_TheUserIsAStudent()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request["role"] = "SecurityOfficer";
        request["employeeNumber"] = "EMP1001";

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        var user = await db.Users.SingleAsync(u => u.Email == "sara@test.ppu.edu");
        Assert.Null(user.EmployeeNumber);
        var roleName = await db.UserRoles.Where(ur => ur.UserId == user.Id)
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).SingleAsync();
        Assert.Equal("Student", roleName);
        Assert.False(await db.AuthorizedOfficers.AnyAsync(a => a.IsRegistered));
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("studentId")]
    [InlineData("email")]
    [InlineData("password")]
    public async Task EmptyField_Returns400ValidationFailed_ForThatField(string field)
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request[field] = "";

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field));
    }

    [Fact]
    public async Task TooLongFirstName_Returns400ValidationFailed()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request["firstName"] = new string('a', 51);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await ApiErrorReader.ReadAsync(response)).Errors!.ContainsKey("firstName"));
    }

    [Fact]
    public async Task MalformedJson_Returns400ValidationFailed()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var token = await AntiforgeryHelper.GetTokenAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, Url);
        request.Content = new StringContent("{ \"firstName\": ", System.Text.Encoding.UTF8, "application/json");
        AntiforgeryHelper.AddToken(request, token);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("VALIDATION_FAILED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task BadPassword_Returns400ValidationFailed_OnPassword()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request["password"] = "password";   // no digit

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey("password"));
    }

    // LAQ-81: the email is also the user name, and Identity allows only some characters in it.
    [Theory]
    [InlineData("o'brien@ppu.edu")]
    [InlineData("<script>alert(1)</script>@ppu.edu")]
    [InlineData("سارة@ppu.edu")]
    public async Task EmailWithCharactersNotAllowed_Returns400OnEmail_AndNoUserIsCreated(string email)
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request["email"] = email;

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.Equal(new[] { "email" }, error.Errors!.Keys);
        Assert.Equal(new[] { "The email can only contain English letters, digits and - . _ @ +." }, error.Errors["email"]);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        Assert.False(await db.Users.AnyAsync());
    }

    [Fact]
    public async Task BadEmailAndBadPassword_Returns400_WithBothFieldErrors()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest();
        request["email"] = "o'brien@ppu.edu";
        request["password"] = "password";   // no digit

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.Equal(new[] { "email", "password" }, error.Errors!.Keys.Order());
    }

    [Fact]
    public async Task DuplicateStudentId_Returns409DuplicateValue_OnStudentIdOnly()
    {
        await TestUsers.CreateStudentAsync(Factory, email: "other@test.ppu.edu", studentId: "S2001");
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("DUPLICATE_VALUE", error.Code);
        Assert.Equal(new[] { "studentId" }, error.Errors!.Keys);
    }

    [Fact]
    public async Task DuplicateEmail_Returns409DuplicateValue_OnEmailOnly()
    {
        await TestUsers.CreateStudentAsync(Factory, email: "sara@test.ppu.edu", studentId: "S9999");
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("DUPLICATE_VALUE", error.Code);
        Assert.Equal(new[] { "email" }, error.Errors!.Keys);
    }

    [Fact]
    public async Task LoggedInCaller_Returns403Forbidden()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("FORBIDDEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task WithoutAntiforgeryToken_Returns400InvalidAntiforgeryToken()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.PostAsJsonAsync(Url, ValidRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_ANTIFORGERY_TOKEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
