using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection = "Graph")]
public sealed class DashboardController : Controller
{
    private readonly IGraphUserService _graphUserService;

    public DashboardController(IGraphUserService graphUserService)
    {
        _graphUserService = graphUserService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard";

        var model = await _graphUserService.GetCurrentUserAsync();

        return View(model);
    }
}