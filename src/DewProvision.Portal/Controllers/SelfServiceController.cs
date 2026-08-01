using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class SelfServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
