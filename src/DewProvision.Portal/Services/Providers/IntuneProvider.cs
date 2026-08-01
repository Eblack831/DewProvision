using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public sealed class IntuneProvider
    : IAutomationProvider
{
    public string Name => "Intune";

    public bool CanExecute(
        ProvisioningTask task)
    {
        return task.AutomationType == Name;
    }

    public async Task ExecuteAsync(
        ProvisioningTask task,
        OnboardingRequest request)
    {
        //
        // Future:
        //
        // Assign Apps
        // Policies
        // Compliance
        //

        await Task.CompletedTask;
    }
}
