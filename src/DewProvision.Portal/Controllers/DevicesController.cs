using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Controllers;


[Authorize]
[AuthorizeForScopes(ScopeKeySection = "Graph")]
public class DevicesController : Controller
{
    private readonly IGraphDeviceService _deviceService;


    public DevicesController(
        IGraphDeviceService deviceService)
    {
        _deviceService = deviceService;
    }


    public async Task<IActionResult> Index()
    {
        var devices = await _deviceService.GetDevicesAsync();

        return View(devices);
    }
}
