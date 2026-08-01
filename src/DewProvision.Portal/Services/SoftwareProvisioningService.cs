using DewProvision.Portal.Data;
using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class SoftwareProvisioningService
{
    public void GenerateTasks(OnboardingRequest request)
    {
        foreach(var softwareId in request.RequestedSoftware)
        {
            var app = SoftwareCatalog.Applications
                .FirstOrDefault(x => x.Id == softwareId);


            if(app is null)
                continue;


            request.Tasks.Add(
                new ProvisioningTask
                {
                    OnboardingRequestId = request.Id,

                    TaskName = $"Install {app.Name}",

                    AssignedTeam = app.AssignedTeam,

                    AutomationType = app.DeploymentMethod,

                    Dependency = "Create AD Account",

                    Status = "Pending"
                });
        }
    }
}
