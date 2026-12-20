using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

public class HomeController : Controller
{
    // GET /
    public IActionResult Index()
    {
        return View();
    }

    // Shown by the exception handler outside Development.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }

    // Shown when a logged-in user opens a page their role may not use.
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
