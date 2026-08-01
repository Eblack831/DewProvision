using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace DewProvision.Portal.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection = "Graph")]
public class GroupsController : Controller
{
    private readonly IGraphGroupService _groupService;

    public GroupsController(IGraphGroupService groupService)
    {
        _groupService = groupService;
    }

    public async Task<IActionResult> Index()
    {
        var groups = await _groupService.GetGroupsAsync();

        return View(groups);
    }
}
