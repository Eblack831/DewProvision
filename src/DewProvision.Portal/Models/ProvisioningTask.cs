namespace DewProvision.Portal.Models;

public sealed class ProvisioningTask
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OnboardingRequestId { get; set; }

    public string TaskName { get; set; } = string.Empty;

    /// <summary>
    /// Ready
    /// Blocked
    /// In Progress
    /// Completed
    /// Failed
    /// Skipped
    /// </summary>
    public string Status { get; set; } = "Ready";

    public string AssignedTeam { get; set; } = "Service Desk";

    /// <summary>
    /// Manual
    /// MicrosoftGraph
    /// NinjaOne
    /// Intune
    /// HaloPSA
    /// PowerShell
    /// </summary>
    public string AutomationType { get; set; } = "Manual";

    /// <summary>
    /// Example:
    /// DeviceAssigned
    /// AccountCreated
    /// DevicePrepared
    /// </summary>
    public string Dependency { get; set; } = string.Empty;

    public string DependencyType { get; set; } = "None";

    public string CompletionEvent { get; set; } = string.Empty;

    public int ExecutionOrder { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? StartedDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public string Notes { get; set; } = string.Empty;
}
