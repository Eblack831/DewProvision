using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers;

public sealed class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Dashboard";
        return View();
    }
}
