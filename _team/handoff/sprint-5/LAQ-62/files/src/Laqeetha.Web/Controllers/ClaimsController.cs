using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Claim pages. They are page shells: the data goes through /api/claims with wwwroot/js/api.js.
// Not logged in -> redirect to the login page; wrong role -> access denied page.
public class ClaimsController : Controller
{
    // GET /Claims/My (PG-05, US-18): the logged-in student's claims with the claim status and the item's current status.
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult My()
    {
        return View();
    }
}
