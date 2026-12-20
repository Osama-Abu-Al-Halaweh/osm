using Laqeetha.Web.Business.DTOs;
using Laqeetha.Web.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers.Api;

// Account endpoints. Thin controller: the rules are in AuthService.
// Anti-forgery is checked for every POST by the global filter (Program.cs).
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // EP-01: POST /api/auth/register/student -> 201 { userId, role }. No automatic login (API-D10).
    [HttpPost("register/student")]
    [AllowAnonymous]
    [AnonymousOnly]
    public async Task<IActionResult> RegisterStudent(RegisterStudentRequest request)
    {
        var response = await _authService.RegisterStudentAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    // EP-02: POST /api/auth/register/officer -> 201 { userId, role }. No automatic login (API-D10).
    [HttpPost("register/officer")]
    [AllowAnonymous]
    [AnonymousOnly]
    public async Task<IActionResult> RegisterOfficer(RegisterOfficerRequest request)
    {
        var response = await _authService.RegisterOfficerAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    // EP-03: POST /api/auth/login -> 200 { userId, firstName, lastName, role } + the authentication cookie.
    [HttpPost("login")]
    [AllowAnonymous]
    [AnonymousOnly]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }

    // EP-04: POST /api/auth/logout -> 204 No Content, and the cookie is cleared. No body.
    [HttpPost("logout")]
    [Authorize(Policy = Policies.Authenticated)]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return NoContent();
    }
}
