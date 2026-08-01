using DewProvision.Portal.Models;
using DewProvision.Portal.Services.Providers;

namespace DewProvision.Portal.Services;

public sealed class ProvisioningTaskRunner
{
    private readonly IEnumerable<IAutomationProvider> _providers;
    private readonly ProvisioningWorkflowEngine _workflow;

    public ProvisioningTaskRunner(
        IEnumerable<IAutomationProvider> providers,
        ProvisioningWorkflowEngine workflow)
    {
        _providers = providers;
        _workflow = workflow;
    }

    public async Task ExecuteAsync(
        OnboardingRequest request)
    {
        while (true)
        {
            var readyTask = request.Tasks
                .Where(x => x.Status == "Ready")
                .OrderBy(x => x.ExecutionOrder)
                .FirstOrDefault();

            if (readyTask is null)
                break;

            var provider = _providers
                .FirstOrDefault(x => x.CanExecute(readyTask));

            if (provider is null)
            {
                readyTask.Status = "Failed";
                readyTask.Notes = "No automation provider found.";
                continue;
            }

            readyTask.Status = "In Progress";
            readyTask.StartedDate = DateTime.UtcNow;

            try
            {
                await provider.ExecuteAsync(
                    readyTask,
                    request);

                _workflow.CompleteTask(
                    readyTask,
                    request.Tasks);
            }
            catch (Exception ex)
            {
                readyTask.Status = "Failed";
                readyTask.Notes = ex.Message;
            }
        }
    }
}
