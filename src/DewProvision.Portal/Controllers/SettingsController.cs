using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
