using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Tests.Integration;

// Small endpoints that exist ONLY in the test project (added to the application by LaqeethaWebApplicationFactory).
// They let the tests check the cookie, anti-forgery and idle-timeout rules before the real endpoints exist.
[ApiController]
[Route("api/test")]
public class TestEndpointsController : ControllerBase
{
    // A protected GET: any logged-in user.
    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        return Ok(new { ok = true });
    }

    // An anonymous POST: used to check the anti-forgery rule.
    [HttpPost("echo")]
    public IActionResult Echo()
    {
        return Ok(new { ok = true });
    }

    // Logs in an existing user by email without a password (test only), with a non-persistent cookie.
    [HttpPost("sign-in")]
    public async Task<IActionResult> SignIn(
        [FromQuery] string email,
        [FromServices] UserManager<User> userManager,
        [FromServices] SignInManager<User> signInManager)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return NotFound();
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return Ok(new { ok = true });
    }
}
