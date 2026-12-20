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
}
