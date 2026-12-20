using Laqeetha.Web.Business.Services.Interfaces;
using Laqeetha.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Tests.Integration;

// Small endpoints that exist ONLY in the test project (added to the application by LaqeethaWebApplicationFactory).
// Sprint 2 has no real protected GET endpoint and no real Student-only or Officer-only endpoint yet,
// so these let the tests check the idle timeout, the policies and ICurrentUser.
[ApiController]
[Route("api/test")]
public class TestEndpointsController : ControllerBase
{
    // Any logged-in user.
    [Authorize(Policy = Policies.Authenticated)]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        return Ok(new { ok = true });
    }

    [Authorize(Policy = Policies.StudentOnly)]
    [HttpGet("student-only")]
    public IActionResult StudentOnly()
    {
        return Ok(new { ok = true });
    }

    [Authorize(Policy = Policies.OfficerOnly)]
    [HttpGet("officer-only")]
    public IActionResult OfficerOnly()
    {
        return Ok(new { ok = true });
    }

    // Returns what ICurrentUser reads from the cookie.
    [Authorize(Policy = Policies.Authenticated)]
    [HttpGet("me")]
    public IActionResult Me([FromServices] ICurrentUser currentUser)
    {
        return Ok(new
        {
            userId = currentUser.UserId,
            role = currentUser.Role,
            isStudent = currentUser.IsStudent,
            isOfficer = currentUser.IsOfficer
        });
    }
}
