using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public sealed class HaloProvider
    : IAutomationProvider
{
    public string Name => "HaloPSA";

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
        // Create Ticket
        // Update Ticket
        // Sync Status
        //

        await Task.CompletedTask;
    }
}
