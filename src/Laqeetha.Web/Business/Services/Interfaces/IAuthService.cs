using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Account rules: registration (and, later, login and logout).
public interface IAuthService
{
    // FR-01: creates a Student account. Does NOT log the user in (API-D10).
    Task<RegisterResponse> RegisterStudentAsync(RegisterStudentRequest request);

    // FR-02: creates a Security Officer account for an authorized, not yet registered Employee Number.
    Task<RegisterResponse> RegisterOfficerAsync(RegisterOfficerRequest request);
}
