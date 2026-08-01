using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class IntegrationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
