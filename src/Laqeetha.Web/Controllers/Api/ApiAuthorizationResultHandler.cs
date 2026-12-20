using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Laqeetha.Web.Controllers.Api;

// Keeps the check order of API-D2 for role policies: authentication (401) -> anti-forgery (400) -> role (403).
// The role policies (StudentOnly, OfficerOnly) are checked by the authorization middleware, which runs BEFORE
// the anti-forgery filter. So when a logged-in caller has the wrong role on a POST, PUT or DELETE under /api,
// this handler checks the anti-forgery token first: missing or invalid -> 400 INVALID_ANTIFORGERY_TOKEN,
// valid -> the normal 403 FORBIDDEN. Everything else is handled by the default handler.
public class ApiAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();
    private readonly IAntiforgery _antiforgery;

    public ApiAuthorizationResultHandler(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        // IsRequestValidAsync is always true for GET requests, so only POST, PUT and DELETE are affected.
        if (authorizeResult.Forbidden
            && context.Request.Path.StartsWithSegments("/api")
            && !await _antiforgery.IsRequestValidAsync(context))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(ApiErrorResponses.InvalidAntiforgeryToken);
            return;
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}
