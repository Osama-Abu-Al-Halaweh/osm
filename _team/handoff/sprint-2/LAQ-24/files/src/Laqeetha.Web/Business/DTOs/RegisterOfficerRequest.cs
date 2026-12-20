using System.ComponentModel.DataAnnotations;

namespace Laqeetha.Web.Business.DTOs;

// EP-02 request body: POST /api/auth/register/officer.
// The attributes are checked before the controller runs; failures return 400 VALIDATION_FAILED.
public class RegisterOfficerRequest
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name must be at most 50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name must be at most 50 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(256, ErrorMessage = "Email must be at most 256 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Employee Number is required.")]
    [StringLength(20, ErrorMessage = "Employee Number must be at most 20 characters.")]
    public string EmployeeNumber { get; set; } = string.Empty;

    // The password policy (8 characters, a letter and a digit) is checked by the service.
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
