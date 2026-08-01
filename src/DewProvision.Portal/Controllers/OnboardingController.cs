using DewProvision.Portal.Models;
using DewProvision.Portal.Data;
using DewProvision.Portal.Services;
using Microsoft.AspNetCore.Mvc;

namespace DewProvision.Portal.Controllers;

public sealed class OnboardingController : Controller
{
    private readonly OnboardingRequestStore _store;
    private readonly ProvisioningTemplateEngine _templateEngine;
    private readonly HardwareRuleService _hardwareRules;
    private readonly SoftwareProvisioningService _softwareProvisioning;
    private readonly ProvisioningWorkflowEngine _workflowEngine;


    public OnboardingController(
        OnboardingRequestStore store,
        ProvisioningTemplateEngine templateEngine,
        HardwareRuleService hardwareRules,
        SoftwareProvisioningService softwareProvisioning,
        ProvisioningWorkflowEngine workflowEngine)
    {
        _store = store;
        _templateEngine = templateEngine;
        _hardwareRules = hardwareRules;
        _softwareProvisioning = softwareProvisioning;
        _workflowEngine = workflowEngine;
    }



    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.SoftwareApplications =
            SoftwareCatalog.Applications
                .Where(x => x.IsActive)
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .ToList();


        return View(new OnboardingRequest());
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(OnboardingRequest request)
    {
        Console.WriteLine("===== ONBOARDING POST RECEIVED =====");

        Console.WriteLine($"Name: {request.FirstName} {request.LastName}");
        Console.WriteLine($"Department: {request.Department}");
        Console.WriteLine($"Job Title: {request.JobTitle}");
        Console.WriteLine($"Hardware Required: {request.HardwareRequired}");
        Console.WriteLine($"Hardware Type: {request.HardwareType}");
        Console.WriteLine($"KnowBe4: {request.KnowBe4Required}");
        Console.WriteLine($"Admin Rights: {request.AdminRightsRequested}");


        if(!ModelState.IsValid)
        {
            Console.WriteLine("===== MODEL STATE INVALID =====");

            foreach(var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }

            LoadSoftwareCatalog();
            return View(request);
        }


        request.Status = OnboardingStatus.Submitted;


        _hardwareRules.ApplyRules(request);

        _templateEngine.GenerateTasks(request);

        _softwareProvisioning.GenerateTasks(request);

// Evaluate workflow and release any initial tasks
_workflowEngine.Evaluate(request.Tasks);

        _store.Add(request);


        Console.WriteLine($"Created Request: {request.Id}");


        return RedirectToAction(
            nameof(Details),
            new { id = request.Id });
    }



    [HttpGet]
    public IActionResult Details(Guid id)
    {
        var request = _store.Get(id);


        if(request is null)
        {
            return NotFound();
        }


        LoadSoftwareCatalog();
            return View(request);
    }
    private void LoadSoftwareCatalog()
    {
        ViewBag.SoftwareApplications =
            SoftwareCatalog.Applications
                .Where(x => x.IsActive)
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Name)
                .ToList();
    }

}










