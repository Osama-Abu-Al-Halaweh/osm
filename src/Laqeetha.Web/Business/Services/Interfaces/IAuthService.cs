using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Account rules: registration, login and logout.
public interface IAuthService
{
    // FR-01: creates a Student account. Does NOT log the user in (API-D10).
    Task<RegisterResponse> RegisterStudentAsync(RegisterStudentRequest request);

    // FR-02: creates a Security Officer account for an authorized, not yet registered Employee Number.
    Task<RegisterResponse> RegisterOfficerAsync(RegisterOfficerRequest request);

    // FR-03: checks the email and password and sets the authentication cookie (not persistent).
    Task<LoginResponse> LoginAsync(LoginRequest request);

    // FR-04: clears the authentication cookie.
    Task LogoutAsync();
}
