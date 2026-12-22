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
}
