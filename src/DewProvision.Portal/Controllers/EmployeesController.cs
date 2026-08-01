using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection = "Graph")]
public sealed class EmployeesController : Controller
{
    private readonly IGraphUserService _graphUserService;
    private readonly IGraphGroupService _graphGroupService;
    private readonly IGraphLicenseService _graphLicenseService;
    private readonly IGraphDeviceService _graphDeviceService;

    public EmployeesController(
        IGraphUserService graphUserService,
        IGraphGroupService graphGroupService,
        IGraphLicenseService graphLicenseService,
        IGraphDeviceService graphDeviceService)
    {
        _graphUserService = graphUserService;
        _graphGroupService = graphGroupService;
        _graphLicenseService = graphLicenseService;
        _graphDeviceService = graphDeviceService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _graphUserService.GetUsersAsync();
        return View(users);
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var user = await _graphUserService.GetUserAsync(id);

        if (user is null)
            return NotFound();

        var model = new EmployeeDetailsViewModel
        {
            User = user,
            Groups = await _graphGroupService.GetUserGroupsAsync(id),
            DirectReports = await _graphUserService.GetDirectReportsAsync(id),
            Licenses = await _graphLicenseService.GetUserLicensesAsync(id),
            Devices = await _graphDeviceService.GetUserDevicesAsync(user.UserPrincipalName),
            ActiveTab = "Overview"
        };

        return View(model);
    }
}


