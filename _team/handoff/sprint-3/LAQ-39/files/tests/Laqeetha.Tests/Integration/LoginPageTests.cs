using System.Net;

namespace Laqeetha.Tests.Integration;

// PG-02 /Account/Login and the two landing pages with their role requirement (US-03).
public class LoginPageTests : IntegrationTestBase
{
    public LoginPageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private Task<HttpClient> LoginAsAsync(string role)
    {
        return role == "Student"
            ? AuthenticationHelper.LoginAsStudentAsync(Factory)
            : AuthenticationHelper.LoginAsOfficerAsync(Factory);
    }

    [Fact]
    public async Task Anonymous_SeesTheLoginForm()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("id=\"login-form\"", html);
        Assert.Contains("name=\"email\"", html);
        Assert.Contains("name=\"password\"", html);
        Assert.Contains("src=\"/js/login.js", html);
    }

    [Theory]
    [InlineData("Student", "/FoundItems")]
    [InlineData("SecurityOfficer", "/FoundItems/Manage")]
    public async Task LoggedIn_IsRedirectedToTheLandingPage(string role, string landingPage)
    {
        var client = await LoginAsAsync(role);

        var response = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(landingPage, response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("Student", "/FoundItems")]
    [InlineData("SecurityOfficer", "/FoundItems/Manage")]
    public async Task LandingPage_OpensForItsRole(string role, string landingPage)
    {
        var client = await LoginAsAsync(role);

        var response = await client.GetAsync(landingPage);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/FoundItems")]
    [InlineData("/FoundItems/Manage")]
    public async Task LandingPage_Anonymous_RedirectsToLogin(string landingPage)
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync(landingPage);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Theory]
    [InlineData("Student", "/FoundItems/Manage")]
    [InlineData("SecurityOfficer", "/FoundItems")]
    public async Task LandingPage_WrongRole_RedirectsToAccessDenied(string role, string landingPage)
    {
        var client = await LoginAsAsync(role);

        var response = await client.GetAsync(landingPage);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Home/AccessDenied", response.Headers.Location?.AbsolutePath);
    }
}
