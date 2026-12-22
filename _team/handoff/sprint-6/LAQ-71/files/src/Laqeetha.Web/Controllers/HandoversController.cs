using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Handover page. It is a page shell: the data goes through /api with wwwroot/js/api.js.
// Not logged in -> redirect to the login page; a Student -> access denied page.
public class HandoversController : Controller
{
    // GET /Handovers/Create/{claimId} (PG-14, US-23): linked from the claim details page (PG-13) for Approved claims.
    // The page only receives the claim id; the API decides if the claim exists and can be handed over.
    [HttpGet("/Handovers/Create/{claimId:int}")]
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult Create(int claimId)
    {
        return View(claimId);
    }
}
