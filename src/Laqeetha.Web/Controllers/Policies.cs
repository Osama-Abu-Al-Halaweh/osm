namespace Laqeetha.Web.Controllers;

// Names of the authorization policies (registered in Program.cs), used as [Authorize(Policy = Policies.StudentOnly)].
// Not logged in -> 401 UNAUTHENTICATED; logged in with the wrong role -> 403 FORBIDDEN (for /api).
public static class Policies
{
    public const string Authenticated = "Authenticated";   // any logged-in user (Student or SecurityOfficer)
    public const string StudentOnly = "StudentOnly";
    public const string OfficerOnly = "OfficerOnly";
}
