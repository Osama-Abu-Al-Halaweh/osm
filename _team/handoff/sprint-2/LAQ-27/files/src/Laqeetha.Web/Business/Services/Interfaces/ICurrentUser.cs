namespace Laqeetha.Web.Business.Services.Interfaces;

// The logged-in caller, read ONLY from the authentication cookie (never from the request body or URL).
// Services use it for ownership checks (for example "is this the Student who created the report?").
public interface ICurrentUser
{
    // The caller's user id. Use it only on endpoints that require a logged-in user.
    int UserId { get; }

    // "Student", "SecurityOfficer", or null when nobody is logged in.
    string? Role { get; }

    bool IsStudent { get; }

    bool IsOfficer { get; }
}
