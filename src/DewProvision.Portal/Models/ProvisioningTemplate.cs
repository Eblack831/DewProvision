namespace DewProvision.Portal.Models;

public sealed class ProvisioningTemplate
{
    public Guid Id { get; set; }
        = Guid.NewGuid();


    public string Name { get; set; }
        = string.Empty;


    public string Trigger { get; set; }
        = string.Empty;


    public string AssignedTeam { get; set; }
        = string.Empty;


    public string AutomationType { get; set; }
        = string.Empty;


    public int Order { get; set; }



    // Halo Workflow Support

    public int GroupNumber { get; set; }


    public string? ParentTaskDependency { get; set; }


    public string? RequiredApprovalStatus { get; set; }
}
