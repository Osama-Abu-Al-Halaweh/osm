using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services;
using Laqeetha.Web.Controllers.Api;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;

namespace Laqeetha.Tests.Unit;

// TT-09: every problem is mapped to the same error body { code, message, errors }.
public class ApiErrorMappingTests
{
    [Fact]
    public void ValidationFailure_Returns400ValidationFailed_WithCamelCaseFieldErrors()
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("FirstName", "First name is required.");

        var result = ApiErrorResponses.ValidationFailed(modelState);

        Assert.Equal(400, result.StatusCode);
        var error = Assert.IsType<ApiError>(result.Value);
        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.NotNull(error.Errors);
        Assert.Equal(new[] { "First name is required." }, error.Errors["firstName"]);
    }

    [Fact]
    public void MalformedJson_Returns400ValidationFailed_WithoutParserDetails()
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("$.email", "'x' is an invalid start of a value. Path: $.email | LineNumber: 0");

        var result = ApiErrorResponses.ValidationFailed(modelState);

        var error = Assert.IsType<ApiError>(result.Value);
        Assert.Equal(ErrorCodes.ValidationFailed, error.Code);
        Assert.Equal(new[] { "The value is not valid." }, error.Errors!["email"]);
    }

    [Fact]
    public void BusinessRuleException_Returns409_WithCodeAndField()
    {
        var context = CreateExceptionContext(
            new BusinessRuleException(ErrorCodes.DuplicateValue, "This email is already registered.", "email"));

        new ApiExceptionFilter(NullLogger<ApiExceptionFilter>.Instance).OnException(context);

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(409, result.StatusCode);
        var error = Assert.IsType<ApiError>(result.Value);
        Assert.Equal(ErrorCodes.DuplicateValue, error.Code);
        Assert.Equal(new[] { "This email is already registered." }, error.Errors!["email"]);
        Assert.True(context.ExceptionHandled);
    }

    [Theory]
    [InlineData(ErrorCodes.ValidationFailed, 400)]
    [InlineData(ErrorCodes.RegistrationRejected, 400)]
    [InlineData(ErrorCodes.InvalidCredentials, 401)]
    [InlineData(ErrorCodes.Forbidden, 403)]
    [InlineData(ErrorCodes.NotFound, 404)]
    [InlineData(ErrorCodes.DuplicateValue, 409)]
    [InlineData(ErrorCodes.ClaimNotPending, 409)]
    [InlineData(ErrorCodes.HandoverNotConfirmed, 400)]
    [InlineData(ErrorCodes.ClaimNotApproved, 409)]
    [InlineData(ErrorCodes.ItemNotReserved, 409)]
    public void StatusCodeFor_MapsEachCode(string code, int expectedStatus)
    {
        Assert.Equal(expectedStatus, ApiExceptionFilter.StatusCodeFor(code));
    }

    [Fact]
    public void UnexpectedException_Returns500InternalError_WithoutInternalDetails()
    {
        var context = CreateExceptionContext(new InvalidOperationException("Secret connection string details"));

        new ApiExceptionFilter(NullLogger<ApiExceptionFilter>.Instance).OnException(context);

        var result = Assert.IsType<ObjectResult>(context.Result);
        Assert.Equal(500, result.StatusCode);
        var error = Assert.IsType<ApiError>(result.Value);
        Assert.Equal(ErrorCodes.InternalError, error.Code);
        Assert.DoesNotContain("Secret", error.Message);
        Assert.Null(error.Errors);
    }

    [Fact]
    public void ExceptionOnPage_IsNotHandledByTheApiFilter()
    {
        var context = CreateExceptionContext(new InvalidOperationException("boom"), "/Home/Index");

        new ApiExceptionFilter(NullLogger<ApiExceptionFilter>.Instance).OnException(context);

        Assert.Null(context.Result);
        Assert.False(context.ExceptionHandled);
    }

    [Fact]
    public void FailedAntiforgeryCheck_OnApi_Returns400InvalidAntiforgeryToken()
    {
        var actionContext = CreateActionContext("/api/auth/login");
        var context = new ResultExecutingContext(actionContext, new List<IFilterMetadata>(),
            new AntiforgeryValidationFailedResult(), controller: new object());

        new AntiforgeryErrorFilter().OnResultExecuting(context);

        var result = Assert.IsType<BadRequestObjectResult>(context.Result);
        var error = Assert.IsType<ApiError>(result.Value);
        Assert.Equal(ErrorCodes.InvalidAntiforgeryToken, error.Code);
        Assert.Null(error.Errors);
    }

    private static ExceptionContext CreateExceptionContext(Exception exception, string path = "/api/test")
    {
        return new ExceptionContext(CreateActionContext(path), new List<IFilterMetadata>())
        {
            Exception = exception
        };
    }

    private static ActionContext CreateActionContext(string path)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = path;
        return new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
    }
}
