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

    // GET /Claims/Review (PG-12, US-19): every claim with a status filter. Security Officers only.
    // Both Review pages use attribute routes, so /Claims/Review/5 always reaches ReviewDetails (never this action).
    [HttpGet("/Claims/Review")]
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult Review()
    {
        return View();
    }

    // GET /Claims/Review/{id} (PG-13, US-19): one claim with its proof details, the found item and the claimant.
    // The page only receives the id; the API decides if the claim exists.
    // The Approve (US-20) and Reject (US-21) actions are added to this page in Sprint 6.
    [HttpGet("/Claims/Review/{id:int}")]
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult ReviewDetails(int id)
    {
        return View(id);
    }
}
