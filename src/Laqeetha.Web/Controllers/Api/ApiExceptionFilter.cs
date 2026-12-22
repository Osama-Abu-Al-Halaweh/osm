using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Laqeetha.Web.Controllers.Api;

// The one place that turns exceptions thrown during an /api request into the JSON error body:
// - BusinessRuleException -> its code, with the status code from StatusCodeFor (409 by default);
// - any other exception   -> 500 INTERNAL_ERROR, logged on the server, with no internal details in the body.
public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        // Pages keep the normal error page.
        if (!context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            return;
        }

        if (context.Exception is BusinessRuleException rule)
        {
            context.Result = new ObjectResult(new ApiError(rule.Code, rule.Message, rule.Errors))
            {
                StatusCode = StatusCodeFor(rule.Code)
            };
        }
        else
        {
            _logger.LogError(context.Exception, "Unexpected error on {Method} {Path}",
                context.HttpContext.Request.Method, context.HttpContext.Request.Path);

            context.Result = new ObjectResult(new ApiError(ErrorCodes.InternalError,
                "Something went wrong. Please try again later."))
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }

        context.ExceptionHandled = true;
    }

    // Status code for a code thrown by a service. Business-rule conflicts are 409.
    public static int StatusCodeFor(string code)
    {
        return code switch
        {
            ErrorCodes.ValidationFailed => StatusCodes.Status400BadRequest,
            ErrorCodes.RegistrationRejected => StatusCodes.Status400BadRequest,
            ErrorCodes.HandoverNotConfirmed => StatusCodes.Status400BadRequest,   // the request is not valid without the confirmation
            ErrorCodes.InvalidCredentials => StatusCodes.Status401Unauthorized,
            ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCodes.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status409Conflict
        };
    }
}
