using Laqeetha.Web.Controllers;
using Laqeetha.Web.Controllers.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Laqeetha.Tests.Integration;

// FR-05 access matrix completeness: the application has exactly the endpoints EP-01 to EP-26 under /api,
// each with the access rule of the API contract. A new or changed endpoint makes this test fail,
// so it cannot be added without its access rule (and its 401/403 tests) being looked at.
public class AccessMatrixCompletenessTests : IntegrationTestBase
{
    private const string AnonymousOnly = "AnonymousOnly";

    // EP, HTTP method, route template, access (the policy name, or AnonymousOnly for register and login).
    private static readonly (string Ep, string Method, string Route, string Access)[] Matrix =
    {
        ("EP-01", "POST", "api/auth/register/student", AnonymousOnly),
        ("EP-02", "POST", "api/auth/register/officer", AnonymousOnly),
        ("EP-03", "POST", "api/auth/login", AnonymousOnly),
        ("EP-04", "POST", "api/auth/logout", Policies.Authenticated),
        ("EP-05", "POST", "api/lost-reports", Policies.StudentOnly),
        ("EP-06", "GET", "api/lost-reports/my", Policies.StudentOnly),
        ("EP-07", "GET", "api/lost-reports", Policies.OfficerOnly),
        ("EP-08", "GET", "api/lost-reports/{id:int}", Policies.Authenticated),
        ("EP-09", "PUT", "api/lost-reports/{id:int}", Policies.StudentOnly),
        ("EP-10", "DELETE", "api/lost-reports/{id:int}", Policies.StudentOnly),
        ("EP-11", "POST", "api/lost-reports/{id:int}/resolve", Policies.StudentOnly),
        ("EP-12", "POST", "api/found-items", Policies.OfficerOnly),
        ("EP-13", "GET", "api/found-items", Policies.Authenticated),
        ("EP-14", "GET", "api/found-items/{id:int}", Policies.Authenticated),
        ("EP-15", "PUT", "api/found-items/{id:int}", Policies.OfficerOnly),
        ("EP-16", "DELETE", "api/found-items/{id:int}", Policies.OfficerOnly),
        ("EP-17", "POST", "api/claims", Policies.StudentOnly),
        ("EP-18", "GET", "api/claims/my", Policies.StudentOnly),
        ("EP-19", "GET", "api/claims", Policies.OfficerOnly),
        ("EP-20", "GET", "api/claims/{id:int}", Policies.Authenticated),
        ("EP-21", "POST", "api/claims/{id:int}/approve", Policies.OfficerOnly),
        ("EP-22", "POST", "api/claims/{id:int}/reject", Policies.OfficerOnly),
        ("EP-23", "GET", "api/notifications", Policies.StudentOnly),
        ("EP-24", "GET", "api/notifications/unread-count", Policies.StudentOnly),
        ("EP-25", "POST", "api/notifications/{id:int}/read", Policies.StudentOnly),
        ("EP-26", "POST", "api/handovers", Policies.OfficerOnly)
    };

    public AccessMatrixCompletenessTests(LaqeethaWebApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public void ApiEndpoints_AreExactlyEp01ToEp26_WithTheirAccessRules()
    {
        var expected = Matrix
            .Select(row => $"{row.Method} {row.Route} {row.Access}")
            .OrderBy(text => text, StringComparer.Ordinal)
            .ToList();

        // Every endpoint the application really has under /api (read from ASP.NET Core routing).
        var endpoints = Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints;
        var actual = endpoints
            .OfType<RouteEndpoint>()
            .Where(endpoint => Route(endpoint).StartsWith("api/", StringComparison.Ordinal))
            .Select(Describe)
            .OrderBy(text => text, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(26, expected.Count);
        Assert.Equal(expected, actual);
    }

    private static string Route(RouteEndpoint endpoint)
    {
        return (endpoint.RoutePattern.RawText ?? string.Empty).TrimStart('/');
    }

    // "POST api/claims/{id:int}/approve OfficerOnly"
    private static string Describe(RouteEndpoint endpoint)
    {
        var methods = endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? new List<string>();
        var method = string.Join(",", methods);

        string access;
        if (endpoint.Metadata.GetMetadata<AnonymousOnlyAttribute>() != null)
        {
            access = AnonymousOnly;
        }
        else
        {
            // The [Authorize(Policy = ...)] attributes on the action and on its controller.
            var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy ?? "(no policy)");
            access = string.Join("+", policies);
            if (access.Length == 0)
            {
                access = "(no access rule)";
            }
        }

        return $"{method} {Route(endpoint)} {access}";
    }
}
