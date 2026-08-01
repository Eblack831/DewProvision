using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public sealed class MicrosoftGraphProvider
    : IAutomationProvider
{
    public string Name => "MicrosoftGraph";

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
        // Create User
        // Assign License
        // Groups
        // MFA
        //

        await Task.CompletedTask;
    }
}
