using DewProvision.Portal.Models;

namespace DewProvision.Portal.Data;

public static class WorkflowActivityCatalog
{
    public static readonly List<WorkflowActivity> Activities =
    [
        new()
        {
            Name = "Create AD Account",
            Provider = "MicrosoftGraph",
            EmitsEvent = "AccountCreated",
            Order = 100
        },

        new()
        {
            Name = "Prepare Device",
            Provider = "Manual",
            DependsOn = "AccountCreated",
            EmitsEvent = "DevicePrepared",
            Order = 200
        },

        new()
        {
            Name = "Enroll Device",
            Provider = "Intune",
            DependsOn = "DevicePrepared",
            EmitsEvent = "DeviceEnrolled",
            Order = 300
        },

        new()
        {
            Name = "Assign Device",
            Provider = "Manual",
            DependsOn = "DeviceEnrolled",
            EmitsEvent = "DeviceAssigned",
            Order = 400
        },

        new()
        {
            Name = "Deploy Microsoft 365",
            Provider = "Intune",
            DependsOn = "DeviceAssigned",
            Order = 500
        },

        new()
        {
            Name = "Deploy Adobe Acrobat",
            Provider = "NinjaOne",
            DependsOn = "DeviceAssigned",
            Order = 510
        },

        new()
        {
            Name = "Assign Visio License",
            Provider = "MicrosoftGraph",
            DependsOn = "DeviceAssigned",
            Order = 520
        },

        new()
        {
            Name = "Setup MFA",
            Provider = "MicrosoftGraph",
            DependsOn = "DeviceAssigned",
            Order = 530
        }
    ];
}
