using System.Net;

namespace Laqeetha.Tests.Integration;

public class HomePageTests : IntegrationTestBase
{
    public HomePageTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task GetHomePage_ReturnsOk()
    {
        var client = AuthenticationHelper.CreateClient(Factory);

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Laqeetha", html);
    }
}
