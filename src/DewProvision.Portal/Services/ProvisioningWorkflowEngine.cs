using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class ProvisioningWorkflowEngine
{
    /// <summary>
    /// Evaluates every task and releases blocked tasks
    /// whose dependencies have been satisfied.
    /// </summary>
    public void Evaluate(List<ProvisioningTask> tasks)
    {
        foreach (var task in tasks.Where(t => t.Status == "Blocked"))
        {
            if (DependencySatisfied(task, tasks))
            {
                task.Status = "Ready";
            }
        }
    }

    private bool DependencySatisfied(
        ProvisioningTask task,
        List<ProvisioningTask> tasks)
    {
        if (string.IsNullOrWhiteSpace(task.Dependency))
            return true;

        switch (task.DependencyType)
        {
            case "None":
                return true;

            case "Task":
                return tasks.Any(t =>
                    t.TaskName == task.Dependency &&
                    t.Status == "Completed");

            case "Event":
                return tasks.Any(t =>
                    t.CompletionEvent == task.Dependency &&
                    t.Status == "Completed");

            default:
                return false;
        }
    }

    public IEnumerable<ProvisioningTask> ReadyTasks(
        IEnumerable<ProvisioningTask> tasks)
    {
        return tasks.Where(t => t.Status == "Ready");
    }

    public void CompleteTask(
        ProvisioningTask task,
        List<ProvisioningTask> tasks)
    {
        task.Status = "Completed";
        task.CompletedDate = DateTime.UtcNow;

        ReleaseEvents(task, tasks);

        Evaluate(tasks);
    }

    private void ReleaseEvents(
        ProvisioningTask completedTask,
        List<ProvisioningTask> tasks)
    {
        if (string.IsNullOrWhiteSpace(completedTask.CompletionEvent))
            return;

        foreach (var task in tasks.Where(t =>
            t.Status == "Blocked" &&
            t.DependencyType == "Event" &&
            t.Dependency == completedTask.CompletionEvent))
        {
            task.Status = "Ready";
        }
    }
}

