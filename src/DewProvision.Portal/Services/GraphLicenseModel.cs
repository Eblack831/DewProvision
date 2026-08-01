namespace DewProvision.Portal.Services;

public sealed class GraphLicenseModel
{
    public string SkuId { get; set; } = string.Empty;
    public string SkuPartNumber { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    public int TotalUnits { get; set; }
    public int AssignedUnits { get; set; }
    public int AvailableUnits { get; set; }

    public double UtilizationPercentage { get; set; }

    public string Status { get; set; } = string.Empty;

    public IReadOnlyList<string> ServicePlans { get; set; } = [];
}
