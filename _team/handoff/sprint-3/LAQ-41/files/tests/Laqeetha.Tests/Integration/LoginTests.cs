using System.Net;
using System.Net.Http.Json;

namespace Laqeetha.Tests.Integration;

// FR-03 / EP-03: POST /api/auth/login.
public class LoginTests : IntegrationTestBase
{
    private const string Url = "/api/auth/login";

    public LoginTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task ValidStudent_Returns200_WithUserAndRole_AndSetsCookie()
    {
        var student = await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url,
            new { email = "student@test.ppu.edu", password = TestUsers.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("Laqeetha.Auth="));
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.Equal(student.Id.ToString(), body!["userId"].ToString());
        Assert.Equal("Sara", body["firstName"].ToString());
        Assert.Equal("Haddad", body["lastName"].ToString());
        Assert.Equal("Student", body["role"].ToString());
    }

    [Fact]
    public async Task ValidOfficer_ReturnsSecurityOfficerRole()
    {
        await TestUsers.CreateOfficerAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url,
            new { email = "officer@test.ppu.edu", password = TestUsers.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.Equal("SecurityOfficer", body!["role"].ToString());
    }

    [Fact]
    public async Task UnknownEmailAndWrongPassword_ReturnTheSame401Body()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = AuthenticationHelper.CreateClient(Factory);

        var unknownEmail = await AntiforgeryHelper.PostJsonAsync(client, Url,
            new { email = "nobody@test.ppu.edu", password = TestUsers.Password });
        var wrongPassword = await AntiforgeryHelper.PostJsonAsync(client, Url,
            new { email = "student@test.ppu.edu", password = "Wrong1234" });

        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        var unknownBody = await unknownEmail.Content.ReadAsStringAsync();
        Assert.Equal(unknownBody, await wrongPassword.Content.ReadAsStringAsync());
        Assert.Equal("INVALID_CREDENTIALS", (await ApiErrorReader.ReadAsync(unknownEmail)).Code);
    }

    [Theory]
    [InlineData("", "Pass1234", "email")]
    [InlineData("student@test.ppu.edu", "", "password")]
    public async Task EmptyField_Returns400ValidationFailed(string email, string password, string field)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url, new { email, password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await ApiErrorReader.ReadAsync(response);
        Assert.Equal("VALIDATION_FAILED", error.Code);
        Assert.True(error.Errors!.ContainsKey(field));
    }

    [Fact]
    public async Task LoggedInCaller_Returns403Forbidden()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "student@test.ppu.edu", TestUsers.Password);

        var response = await AntiforgeryHelper.PostJsonAsync(client, Url,
            new { email = "student@test.ppu.edu", password = TestUsers.Password });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("FORBIDDEN", (await ApiErrorReader.ReadAsync(response)).Code);
    }

    [Fact]
    public async Task LoginCookie_WorksOnAProtectedEndpoint()
    {
        await TestUsers.CreateStudentAsync(Factory);
        var client = await AuthenticationHelper.CreateAuthenticatedClientAsync(Factory, "student@test.ppu.edu", TestUsers.Password);

        var response = await client.GetAsync("/api/lost-reports/my");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
