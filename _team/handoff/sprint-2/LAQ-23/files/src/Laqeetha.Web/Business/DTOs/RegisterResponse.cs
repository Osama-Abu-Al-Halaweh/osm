namespace Laqeetha.Web.Business.DTOs;

// EP-01 / EP-02 response body (201 Created): { "userId": 12, "role": "Student" }.
public class RegisterResponse
{
    public int UserId { get; set; }

    public string Role { get; set; } = string.Empty;
}
