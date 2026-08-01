using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public sealed class ManualProvider
    : IAutomationProvider
{
    public string Name => "Manual";

    public bool CanExecute(
        ProvisioningTask task)
    {
        return task.AutomationType == Name;
    }

    public Task ExecuteAsync(
        ProvisioningTask task,
        OnboardingRequest request)
    {
        task.Notes =
            "Waiting for technician.";

        return Task.CompletedTask;
    }
}
