using DewProvision.Portal.Data;
using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class ProvisioningTemplateEngine
{
    public void GenerateTasks(OnboardingRequest request)
    {
        request.Tasks.Clear();

        request.Status = OnboardingStatus.Evaluating;


        var createdTasks = new HashSet<string>();


        foreach(var template in ProvisioningTemplateCatalog.Templates
            .OrderBy(x => x.Order))
        {
            if(!TriggerMatches(template, request))
                continue;


            if(!ApprovalMatches(template, request))
                continue;


            if(!DependencySatisfied(
                template,
                createdTasks))
                continue;



            request.Tasks.Add(
                new ProvisioningTask
                {
                    OnboardingRequestId = request.Id,

                    TaskName = template.Name,

                    AssignedTeam = template.AssignedTeam,

                    AutomationType = template.AutomationType,

                    Dependency = template.ParentTaskDependency ?? string.Empty,

                    Status = string.IsNullOrWhiteSpace(template.ParentTaskDependency)
                            ? "Ready"
                            : "Blocked",

                    DependencyType = string.IsNullOrWhiteSpace(template.ParentTaskDependency)
                            ? "None"
                            : "Task",

                    ExecutionOrder = template.Order
                });


            createdTasks.Add(template.Name);
        }


        request.Status = OnboardingStatus.Provisioning;
    }




    private static bool TriggerMatches(
        ProvisioningTemplate template,
        OnboardingRequest request)
    {
        return template.Trigger switch
        {
            "Always" =>
                true,

            "Approval" =>
                true,

            "HardwareRequired" =>
                request.HardwareRequired,

            "KnowBe4Required" =>
                request.KnowBe4Required,

            "AdminRightsRequested" =>
                request.AdminRightsRequested,

            "SharedDriveRequired" =>
                request.SharedDriveRequired,

            "HaloAgentAccessRequired" =>
                request.HaloAgentAccessRequired,

            "IsDmsEucResource" =>
                request.IsDmsEucResource,

            "IsDmsNocEngineer" =>
                request.IsDmsNocEngineer,

            _ =>
                false
        };
    }




    private static bool ApprovalMatches(
        ProvisioningTemplate template,
        OnboardingRequest request)
    {
        if(string.IsNullOrWhiteSpace(
            template.RequiredApprovalStatus))
        {
            return true;
        }


        return request.ApprovalStatus
            .Equals(
                template.RequiredApprovalStatus,
                StringComparison.OrdinalIgnoreCase);
    }





    private static bool DependencySatisfied(
        ProvisioningTemplate template,
        HashSet<string> createdTasks)
    {
        if(string.IsNullOrWhiteSpace(
            template.ParentTaskDependency))
        {
            return true;
        }


        return createdTasks.Contains(
            template.ParentTaskDependency);
    }
}

