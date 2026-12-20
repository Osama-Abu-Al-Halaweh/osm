namespace Laqeetha.Web.Business.DTOs;

// EP-03 response body (200 + cookie): { "userId": 12, "firstName": "Sara", "lastName": "Haddad", "role": "Student" }.
// The page uses the role to choose the landing page (API-D11).
public class LoginResponse
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}
