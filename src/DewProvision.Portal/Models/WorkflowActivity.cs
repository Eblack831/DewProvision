namespace DewProvision.Portal.Models;

public sealed class WorkflowActivity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; }
        = string.Empty;

    public string Provider { get; set; }
        = "Manual";

    public string DependsOn { get; set; }
        = string.Empty;

    public string EmitsEvent { get; set; }
        = string.Empty;

    public string AssignedTeam { get; set; }
        = "Service Desk";

    public bool RequiresApproval { get; set; }

    public int Order { get; set; }

    public bool Enabled { get; set; } = true;
}
