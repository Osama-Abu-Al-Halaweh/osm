using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Found item pages. Not logged in -> redirect to the login page; wrong role -> access denied page.
public class FoundItemsController : Controller
{
    // GET /FoundItems (PG-03, US-15): the Student landing page. The catalog of Available found items
    // with keyword, location and date-range filters; each item links to its details page.
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult Index()
    {
        return View();
    }

    // GET /FoundItems/Details/{id} (PG-04, US-17): one found item and the Claim form. Students only.
    // The page only receives the id; the API decides if the item exists and is still Available (404 otherwise).
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult Details(int id)
    {
        return View(id);
    }

    // GET /FoundItems/Manage (PG-10, US-16): the Security Officer landing page.
    // Every found item in any status, with keyword, location and date-range filters.
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult Manage()
    {
        return View();
    }

    // GET /FoundItems/Create (PG-11, US-12): the form to register a found item. Security Officers only.
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult Create()
    {
        return View();
    }

    // GET /FoundItems/Edit/{id} (PG-11, US-13): the same form, filled with the item. Security Officers only.
    // The page only receives the id; the API decides if the item exists and is still Available.
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult Edit(int id)
    {
        return View(id);
    }
}
