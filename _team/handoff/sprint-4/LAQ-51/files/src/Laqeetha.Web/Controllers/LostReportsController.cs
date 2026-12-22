using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Lost Report pages. They are page shells: the data goes through /api/lost-reports with wwwroot/js/api.js.
// Not logged in -> redirect to the login page; wrong role -> access denied page.
public class LostReportsController : Controller
{
    // GET /LostReports/My (PG-06, US-07): the logged-in student's own reports with their statuses. Students only.
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult My()
    {
        return View();
    }

    // GET /LostReports/Create (PG-07, US-06): the form to report a lost item. Students only.
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult Create()
    {
        return View();
    }

    // GET /LostReports/Edit/{id} (PG-07, US-08): the same form, filled with the report. Students only.
    // The page only receives the id; the API decides if the report exists, is the caller's and is still Open.
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult Edit(int id)
    {
        return View(id);
    }

    // GET /LostReports/All (PG-15, US-11): every report with its owner, read-only. Security Officers only.
    [Authorize(Policy = Policies.OfficerOnly)]
    public IActionResult All()
    {
        return View();
    }
}
