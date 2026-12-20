using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Laqeetha.Web.Controllers.Api;

// API-D8: a logged-in user calling register or login gets 403 FORBIDDEN.
// Order 1001: it runs after the anti-forgery check (order 1000) and before model validation,
// which keeps the check order: authentication -> anti-forgery -> role (403) -> validation (400).
[AttributeUsage(AttributeTargets.Method)]
public class AnonymousOnlyAttribute : Attribute, IAuthorizationFilter, IOrderedFilter
{
    public int Order => 1001;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated == true)
        {
            context.Result = new ObjectResult(ApiErrorResponses.Forbidden)
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
