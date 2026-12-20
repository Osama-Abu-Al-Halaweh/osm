using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-01 /Account/Register: the page shell (anonymous only) and the account it creates.
public class RegisterPageTests : IntegrationTestBase
{
    private const string Url = "/Account/Register";

    public RegisterPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task Anonymous_SeesTheStudentForm()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"student-form\"", html);
        foreach (var field in new[] { "firstName", "lastName", "studentId", "email", "password" })
        {
            Assert.Contains($"name=\"{field}\"", html);
            Assert.Contains($"data-error-for=\"{field}\"", html);
        }

        Assert.Contains("src=\"/js/register.js", html);
    }

    [Fact]
    public async Task Anonymous_SeesTheOfficerForm()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var html = await client.GetStringAsync(Url);

        Assert.Contains("id=\"officer-form\"", html);
        Assert.Contains("value=\"SecurityOfficer\"", html);
        Assert.Contains("name=\"employeeNumber\"", html);
        Assert.Contains("data-error-for=\"employeeNumber\"", html);
    }

    [Theory]
    [InlineData("Student", "/FoundItems")]
    [InlineData("SecurityOfficer", "/FoundItems/Manage")]
    public async Task LoggedIn_IsRedirectedToTheLandingPage(string role, string landingPage)
    {
        var client = role == "Student"
            ? await AuthenticationHelper.LoginAsStudentAsync(Factory)
            : await AuthenticationHelper.LoginAsOfficerAsync(Factory);

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(landingPage, response.Headers.Location?.OriginalString);
    }

    // AC-1: the account the form creates (EP-01) can log in (EP-03).
    [Fact]
    public async Task RegisteredStudent_CanLogIn()
    {
        var client = AuthenticationHelper.CreateClient(Factory);
        var register = await AntiforgeryHelper.PostJsonAsync(client, "/api/auth/register/student", new
        {
            firstName = "Lina",
            lastName = "Saleh",
            studentId = "S2001",
            email = "lina@test.ppu.edu",
            password = "Pass1234"
        });

        var login = await AntiforgeryHelper.PostJsonAsync(client, "/api/auth/login",
            new { email = "lina@test.ppu.edu", password = "Pass1234" });

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }
}
