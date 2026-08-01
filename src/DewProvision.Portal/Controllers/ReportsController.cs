using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
