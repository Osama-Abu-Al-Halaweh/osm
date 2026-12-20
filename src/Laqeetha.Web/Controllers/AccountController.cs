using Laqeetha.Web.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Laqeetha.Web.Controllers;

// Account pages. They are page shells: the forms send their data to /api/auth/... with wwwroot/js/api.js.
public class AccountController : Controller
{
    // GET /Account/Register (PG-01). Anonymous only: a logged-in user goes to their landing page.
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect(LandingPage());
        }

        return View();
    }

    // GET /Account/Login (PG-02). Anonymous only: a logged-in user goes to their landing page.
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return Redirect(LandingPage());
        }

        return View();
    }

    // The landing page of the logged-in user's role: Student -> found items catalog, Officer -> management.
    private string LandingPage()
    {
        return User.IsInRole(AppRole.SecurityOfficer) ? "/FoundItems/Manage" : "/FoundItems";
    }
}
