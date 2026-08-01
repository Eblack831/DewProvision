using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services.Providers;

public interface IAutomationProvider
{
    string Name { get; }

    bool CanExecute(ProvisioningTask task);

    Task ExecuteAsync(
        ProvisioningTask task,
        OnboardingRequest request);
}
