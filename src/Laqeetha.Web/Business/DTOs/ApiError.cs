namespace Laqeetha.Web.Business.DTOs;

// The one error body of the API (API-D1): { "code": "...", "message": "...", "errors": { "field": ["..."] } }.
// Errors is null unless the problem is about specific fields.
public class ApiError
{
    public string Code { get; }

    public string Message { get; }

    public Dictionary<string, string[]>? Errors { get; }

    public ApiError(string code, string message, Dictionary<string, string[]>? errors = null)
    {
        Code = code;
        Message = message;
        Errors = errors;
    }
}
