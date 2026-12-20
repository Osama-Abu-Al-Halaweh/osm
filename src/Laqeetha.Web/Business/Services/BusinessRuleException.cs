namespace Laqeetha.Web.Business.Services;

// Thrown by a service when a request breaks a rule (for example a duplicate email).
// ApiExceptionFilter turns it into the JSON error body; the status code depends on the code (409 by default).
public class BusinessRuleException : Exception
{
    public string Code { get; }

    // Field-level messages, or null when the problem is not about one field.
    public Dictionary<string, string[]>? Errors { get; }

    public BusinessRuleException(string code, string message, string? field = null)
        : base(message)
    {
        Code = code;
        if (field != null)
        {
            Errors = new Dictionary<string, string[]> { [field] = new[] { message } };
        }
    }

    // For problems about several fields at once (for example a duplicate Student ID AND a duplicate email).
    public BusinessRuleException(string code, string message, Dictionary<string, string[]> errors)
        : base(message)
    {
        Code = code;
        Errors = errors;
    }
}
