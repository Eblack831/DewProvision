using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class ReportingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
