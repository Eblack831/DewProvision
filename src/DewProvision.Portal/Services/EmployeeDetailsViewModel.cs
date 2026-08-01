namespace DewProvision.Portal.Services;

public sealed class EmployeeDetailsViewModel
{
    public GraphUserModel User { get; set; } = new();

    public IReadOnlyList<GraphGroupModel> Groups { get; set; } = [];

    public IReadOnlyList<GraphUserModel> DirectReports { get; set; } = [];

    public IReadOnlyList<GraphLicenseModel> Licenses { get; set; } = [];

    public IReadOnlyList<GraphDeviceModel> Devices { get; set; } = [];

    public string ActiveTab { get; set; } = "Overview";
}

