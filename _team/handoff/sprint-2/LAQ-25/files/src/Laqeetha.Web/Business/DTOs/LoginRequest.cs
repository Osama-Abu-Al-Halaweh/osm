using System.ComponentModel.DataAnnotations;

namespace Laqeetha.Web.Business.DTOs;

// EP-03 request body: POST /api/auth/login.
public class LoginRequest
{
    [Required(ErrorMessage = "Email is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
