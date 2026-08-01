namespace DewProvision.Portal.Models;

public sealed class Organization
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string TenantId { get; set; } = string.Empty;

    public string PrimaryDomain { get; set; } = string.Empty;

    public string UsernameFormat { get; set; }
        = "FirstInitialLastName";

    public string DefaultUsageLocation { get; set; }
        = "US";

    public string Country { get; set; }
        = "United States";

    public bool AccountEnabled { get; set; }
        = true;

    // Future Active Directory OU
    public string DefaultOu { get; set; }
        = string.Empty;

    // HaloPSA
    public int? HaloOrganizationId { get; set; }

    // NinjaOne
    public int? NinjaOrganizationId { get; set; }

    // Intune
    public string DefaultEnrollmentProfile { get; set; }
        = string.Empty;

    // Microsoft 365
    public List<string> DefaultLicenseSkus { get; set; }
        = [];

    public List<string> DefaultGroupIds { get; set; }
        = [];

    public bool IsActive { get; set; }
        = true;
}
