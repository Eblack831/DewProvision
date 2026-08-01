using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers
{
    public class CommunicationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
