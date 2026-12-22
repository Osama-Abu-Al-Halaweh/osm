using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Notifications page. It is a page shell: the data goes through /api/notifications with wwwroot/js/api.js.
// Not logged in -> redirect to the login page; an Officer -> access denied page.
public class NotificationsController : Controller
{
    // GET /Notifications (PG-09, US-22): the logged-in student's notifications, newest first, with "Mark as read".
    [Authorize(Policy = Policies.StudentOnly)]
    public IActionResult Index()
    {
        return View();
    }
}
