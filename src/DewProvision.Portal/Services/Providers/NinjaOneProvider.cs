using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public sealed class NinjaOneProvider
    : IAutomationProvider
{
    public string Name => "NinjaOne";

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
        // Deploy Software
        // Execute Scripts
        //

        await Task.CompletedTask;
    }
}
