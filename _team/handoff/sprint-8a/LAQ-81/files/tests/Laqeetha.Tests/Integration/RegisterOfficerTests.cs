using System.Net;
using System.Net.Http.Json;
using Laqeetha.Web.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-02 / EP-02: POST /api/auth/register/officer.
// The sample authorized Employee Numbers EMP1001..EMP1004 come from the migration (all not registered).
public class RegisterOfficerTests : IntegrationTestBase
{
    private const string Url = "/api/auth/register/officer";

    public RegisterOfficerTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private static Dictionary<string, string> ValidRequest(string employeeNumber = "EMP1001", string email = "omar@test.ppu.edu")
    {
        return new Dictionary<string, string>
        {
            ["firstName"] = "Omar",
            ["lastName"] = "Saleh",
            ["email"] = email,
            ["employeeNumber"] = employeeNumber,
            ["password"] = "Pass1234"
        };
    }

    [Fact]
    public async Task ValidRequest_Returns201_AndMarksEmployeeNumberRegistered()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.Equal("SecurityOfficer", body!["role"].ToString());

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
        Assert.True((await db.AuthorizedOfficers.SingleAsync(a => a.EmployeeNumber == "EMP1001")).IsRegistered);
        var user = await db.Users.SingleAsync(u => u.Email == "omar@test.ppu.edu");
        Assert.Equal("EMP1001", user.EmployeeNumber);
        Assert.Null(user.StudentId);
        var roleName = await db.UserRoles.Where(ur => ur.UserId == user.Id)
            .Join(db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name).SingleAsync();
        Assert.Equal("SecurityOfficer", roleName);
    }

    [Fact]
    public async Task UnknownAndAlreadyRegisteredNumbers_ReturnTheSame400Body()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var first = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP1002", "first@test.ppu.edu"));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var unknown = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP9999", "a@test.ppu.edu"));
        var registered = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP1002", "b@test.ppu.edu"));

        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, registered.StatusCode);
        var unknownBody = await unknown.Content.ReadAsStringAsync();
        Assert.Equal(unknownBody, await registered.Content.ReadAsStringAsync());

        var error = await ApiErrorReader.ReadAsync(unknown);
        Assert.Equal("REGISTRATION_REJECTED", error.Code);
        Assert.Equal("Registration could not be completed. Please check your details.", error.Message);
        Assert.Null(error.Errors);
    }

    [Fact]
    public async Task DuplicateEmail_Returns409DuplicateValue_OnEmail()
    {
        await TestUsers.CreateStudentAsync(Factory, email: "omar@test.ppu.edu");
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("DUPLICATE_VALUE", error.Code);
        Assert.Equal(new[] { "email" }, error.Errors!.Keys);
    }

    [Fact]
    public async Task UnknownNumberAndDuplicateEmail_ReturnsRegistrationRejected_BecauseTheNumberIsCheckedFirst()
    {
        await TestUsers.CreateStudentAsync(Factory, email: "omar@test.ppu.edu");
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP9999"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("REGISTRATION_REJECTED", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("email")]
    [InlineData("employeeNumber")]
    [InlineData("password")]
    public async Task EmptyField_Returns400ValidationFailed(string field)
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
    public async Task BadPassword_Returns400ValidationFailed_BeforeTheEmployeeNumberCheck()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest("EMP9999");
        request["password"] = "12345678";   // no letter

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
    [InlineData("عمر@ppu.edu")]
    public async Task EmailWithCharactersNotAllowed_Returns400OnEmail_AndTheEmployeeNumberStaysFree(string email)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP1001", email));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.Equal(new[] { "email" }, error.Errors!.Keys);
        Assert.Equal(new[] { "The email can only contain English letters, digits and - . _ @ +." }, error.Errors["email"]);

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
            Assert.False(await db.Users.AnyAsync());
            Assert.False((await db.AuthorizedOfficers.SingleAsync(a => a.EmployeeNumber == "EMP1001")).IsRegistered);
        }

        // The same Employee Number still works with a normal email.
        var second = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest("EMP1001"));
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task BadEmailAndBadPassword_Returns400_WithBothFieldErrors_BeforeTheEmployeeNumberCheck()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var request = ValidRequest("EMP9999", "o'brien@ppu.edu");   // unknown number: it is checked later
        request["password"] = "12345678";                           // no letter

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.Equal(new[] { "email", "password" }, error.Errors!.Keys.Order());
    }

    [Fact]
    public async Task LoggedInCaller_Returns403Forbidden()
    {
        var client = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, ValidRequest());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("FORBIDDEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }
}
