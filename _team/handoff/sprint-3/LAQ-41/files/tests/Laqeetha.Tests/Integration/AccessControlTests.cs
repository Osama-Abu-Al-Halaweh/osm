using System.Net;

namespace Laqeetha.Tests.Integration;

// FR-05: role-based access control on EP-01 to EP-04 and on the three policies.
public class AccessControlTests : IntegrationTestBase
{
    public AccessControlTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    private Task<HttpClient> LoginAsAsync(string role)
    {
        return role == "Student"
            ? AuthenticationHelper.LoginAsStudentAsync(Factory)
            : AuthenticationHelper.LoginAsOfficerAsync(Factory);
    }

    // EP-01, EP-02, EP-03 are for anonymous callers: a logged-in user gets 403 (API-D8).
    [Theory]
    [InlineData("/api/auth/register/student", "Student")]
    [InlineData("/api/auth/register/student", "SecurityOfficer")]
    [InlineData("/api/auth/register/officer", "Student")]
    [InlineData("/api/auth/register/officer", "SecurityOfficer")]
    [InlineData("/api/auth/login", "Student")]
    [InlineData("/api/auth/login", "SecurityOfficer")]
    public async Task AnonymousOnlyEndpoints_LoggedIn_Get403(string url, string role)
    {
        var client = await LoginAsAsync(role);

        await AccessAssertions.Gets403Async(client, HttpMethod.Post, url);
    }

    // EP-04 needs a logged-in user.
    [Fact]
    public async Task Logout_Anonymous_Gets401()
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Post, "/api/auth/logout");
    }

    [Theory]
    [InlineData("Student")]
    [InlineData("SecurityOfficer")]
    public async Task Logout_BothRoles_Get204(string role)
    {
        var client = await LoginAsAsync(role);

        var response = await AntiforgeryHelper.PostJsonAsync(client, "/api/auth/logout");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    // The three policies on real endpoints: Authenticated (EP-08), StudentOnly (EP-06), OfficerOnly (EP-07).
    [Theory]
    [InlineData("/api/lost-reports/1")]
    [InlineData("/api/lost-reports/my")]
    [InlineData("/api/lost-reports")]
    public async Task Policies_Anonymous_Get401(string url)
    {
        await AccessAssertions.AnonymousGets401Async(Factory, HttpMethod.Get, url);
    }

    [Fact]
    public async Task StudentOnly_Officer_Gets403_Student_Gets200()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(officer, HttpMethod.Get, "/api/lost-reports/my");
        Assert.Equal(HttpStatusCode.OK, (await student.GetAsync("/api/lost-reports/my")).StatusCode);
    }

    [Fact]
    public async Task OfficerOnly_Student_Gets403_Officer_Gets200()
    {
        var officer = await AuthenticationHelper.LoginAsOfficerAsync(Factory);
        var student = await AuthenticationHelper.LoginAsStudentAsync(Factory);

        await AccessAssertions.Gets403Async(student, HttpMethod.Get, "/api/lost-reports");
        Assert.Equal(HttpStatusCode.OK, (await officer.GetAsync("/api/lost-reports")).StatusCode);
    }
}
