using DewProvision.Portal.Models;

namespace DewProvision.Portal.Data;

public static class ProvisioningTemplateCatalog
{
    public static readonly List<ProvisioningTemplate> Templates =
    [
        new()
        {
            Name = "Create AD Account",
            Trigger = "Approval",
            RequiredApprovalStatus = "Approved",
            AssignedTeam = "Systems",
            AutomationType = "Entra / Active Directory",
            GroupNumber = 1,
            Order = 1
        },


        new()
        {
            Name = "Deploy Hardware",
            Trigger = "HardwareRequired",
            AssignedTeam = "Service Desk",
            AutomationType = "Manual",
            GroupNumber = 1,
            Order = 2
        },


        new()
        {
            Name = "Image Hardware",
            Trigger = "HardwareRequired",
            ParentTaskDependency = "Deploy Hardware",
            AssignedTeam = "Service Desk",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 3
        },


        new()
        {
            Name = "Asset Received by Service Desk",
            Trigger = "HardwareRequired",
            ParentTaskDependency = "Image Hardware",
            AssignedTeam = "Service Desk",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 4
        },


        new()
        {
            Name = "Validate KnowBe4 Account",
            Trigger = "KnowBe4Required",
            ParentTaskDependency = "Create AD Account",
            AssignedTeam = "Security",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 5
        },


        new()
        {
            Name = "Review Administrator Rights Request",
            Trigger = "AdminRightsRequested",
            AssignedTeam = "Systems",
            AutomationType = "Approval",
            GroupNumber = 1,
            Order = 6
        },


        new()
        {
            Name = "Configure Shared Drive Access",
            Trigger = "SharedDriveRequired",
            ParentTaskDependency = "Create AD Account",
            AssignedTeam = "Systems",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 7
        },


        new()
        {
            Name = "Add Halo Team Membership",
            Trigger = "HaloAgentAccessRequired",
            ParentTaskDependency = "Create AD Account",
            AssignedTeam = "Systems",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 8
        },


        new()
        {
            Name = "Add DMS EUC Access",
            Trigger = "IsDmsEucResource",
            ParentTaskDependency = "Create AD Account",
            AssignedTeam = "Systems",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 9
        },


        new()
        {
            Name = "Add DMS NOC Access",
            Trigger = "IsDmsNocEngineer",
            ParentTaskDependency = "Create AD Account",
            AssignedTeam = "Systems",
            AutomationType = "Manual",
            GroupNumber = -1,
            Order = 10
        }
    ];
}
