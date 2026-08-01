using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class GovernanceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
