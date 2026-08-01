using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection = "Graph")]
public class LicensesController : Controller
{
    private readonly IGraphLicenseService _licenseService;

    public LicensesController(IGraphLicenseService licenseService)
    {
        _licenseService = licenseService;
    }

    public async Task<IActionResult> Index()
    {
        var licenses = await _licenseService.GetLicensesAsync();
        return View(licenses);
    }
}
