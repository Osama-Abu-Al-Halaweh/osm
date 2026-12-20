using Laqeetha.Web.Business.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Laqeetha.Web.Controllers.Api;

// Builds the JSON error responses that do not come from an exception
// (model validation, authentication, access denied, anti-forgery).
public static class ApiErrorResponses
{
    public static readonly ApiError Unauthenticated =
        new(ErrorCodes.Unauthenticated, "You need to log in to continue.");

    public static readonly ApiError Forbidden =
        new(ErrorCodes.Forbidden, "You do not have permission to do this.");

    public static readonly ApiError InvalidAntiforgeryToken =
        new(ErrorCodes.InvalidAntiforgeryToken, "The security token is missing or invalid. Please reload the page and try again.");

    // 400 VALIDATION_FAILED with the field errors (empty fields, too long values, malformed JSON).
    public static BadRequestObjectResult ValidationFailed(ModelStateDictionary modelState)
    {
        var errors = new Dictionary<string, string[]>();

        foreach (var (key, entry) in modelState)
        {
            if (entry.Errors.Count == 0)
            {
                continue;
            }

            if (key.StartsWith('$'))
            {
                // Malformed JSON: the key is a JSON path such as "$" or "$.email". Never show the parser's details.
                var field = key.Length > 2 ? key.Substring(2) : "body";
                errors[field] = new[] { "The value is not valid." };
            }
            else
            {
                errors[ToCamelCase(key)] = entry.Errors
                    .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "The value is not valid." : e.ErrorMessage)
                    .ToArray();
            }
        }

        return new BadRequestObjectResult(new ApiError(ErrorCodes.ValidationFailed,
            "Some fields are not valid. Please check them and try again.", errors));
    }

    // "FirstName" -> "firstName", so field names match the JSON request.
    private static string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name) || char.IsLower(name[0]))
        {
            return name;
        }

        return char.ToLowerInvariant(name[0]) + name.Substring(1);
    }
}
