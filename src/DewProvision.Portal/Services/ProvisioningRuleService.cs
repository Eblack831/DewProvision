using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class ProvisioningRuleService
{
    public void GenerateTasks(OnboardingRequest request)
    {
        request.Status = OnboardingStatus.Evaluating;


        // Always create AD account

        AddTask(
            request,
            "Create AD Account",
            "Systems",
            "Entra / Active Directory"
        );



        // Hardware workflow

        if(request.HardwareRequired)
        {
            AddTask(
                request,
                "Deploy Hardware",
                "Service Desk",
                "Manual"
            );


            AddTask(
                request,
                "Image Hardware",
                "Service Desk",
                "Manual"
            );


            AddTask(
                request,
                "Asset Received by Service Desk",
                "Service Desk",
                "Manual"
            );


            AddTask(
                request,
                "Provide Asset to Service Desk and Update Inventory",
                "Service Desk",
                "Manual"
            );
        }



        // KnowBe4

        if(request.KnowBe4Required)
        {
            AddTask(
                request,
                "Validate KnowBe4 Account",
                "Security",
                "Manual"
            );
        }



        // Admin Rights

        if(request.AdminRightsRequested)
        {
            AddTask(
                request,
                "Review Administrator Rights Request",
                "Systems",
                "Approval"
            );
        }



        // Shared Drive

        if(request.SharedDriveRequired)
        {
            AddTask(
                request,
                "Configure Shared Drive Access",
                "Systems",
                "Manual"
            );
        }


        request.Status = OnboardingStatus.Provisioning;
    }



    private static void AddTask(
        OnboardingRequest request,
        string name,
        string team,
        string automation)
    {
        request.Tasks.Add(
            new ProvisioningTask
            {
                OnboardingRequestId = request.Id,

                TaskName = name,

                AssignedTeam = team,

                AutomationType = automation,

                Status = "Pending"
            });
    }
}
