using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class ProvisioningController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
