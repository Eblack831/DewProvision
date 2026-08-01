namespace DewProvision.Portal.Models;

public sealed class SoftwareApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();


    public string Name { get; set; } = string.Empty;


    public string Category { get; set; } = string.Empty;

    public bool RequiresLicense { get; set; }



    // Deployment Routing

    public string DeploymentMethod { get; set; }
        = "Manual";


    public string NinjaPackageName { get; set; }
        = string.Empty;


    public string IntuneApplicationName { get; set; }
        = string.Empty;



    // Workflow

    public bool RequiresApproval { get; set; }


    public string AssignedTeam { get; set; }
        = "Service Desk";



    public bool IsActive { get; set; }
        = true;
}

