using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class AdministrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
