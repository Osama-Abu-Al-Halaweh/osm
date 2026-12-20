using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;

namespace Laqeetha.Web.Controllers.Api;

// When the anti-forgery check fails on an /api request, MVC would return an empty 400.
// This filter replaces it with the JSON error body: 400 { code: "INVALID_ANTIFORGERY_TOKEN", ... }.
// It is an "always run" filter, so it also sees the result of the anti-forgery check (an authorization filter).
// Order -3000: it must run before [ApiController] turns the empty 400 into a ProblemDetails body (order -2000).
public class AntiforgeryErrorFilter : IAlwaysRunResultFilter, IOrderedFilter
{
    public int Order => -3000;

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is IAntiforgeryValidationFailedResult
            && context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            context.Result = new BadRequestObjectResult(new
            {
                code = "INVALID_ANTIFORGERY_TOKEN",
                message = "The security token is missing or invalid. Please reload the page and try again.",
                errors = (object?)null
            });
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
