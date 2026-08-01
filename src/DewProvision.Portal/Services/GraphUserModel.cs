namespace DewProvision.Portal.Services;

public sealed class GraphUserModel
{
    public string Id { get; set; } = string.Empty;


    // Identity

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string UserPrincipalName { get; set; } = string.Empty;

    public string EmployeeId { get; set; } = string.Empty;


    // Account

    public bool AccountEnabled { get; set; }

    public string UserType { get; set; } = string.Empty;

    public DateTimeOffset? CreatedDateTime { get; set; }

    public DateTimeOffset? LastSignInDateTime { get; set; }


    // Organization

    public string Department { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string OfficeLocation { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;


    // Contact

    public string MobilePhone { get; set; } = string.Empty;

    public string BusinessPhones { get; set; } = string.Empty;


    // Location

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;


    // Manager

    public string? ManagerId { get; set; }

    public string? ManagerName { get; set; }

    public string? ManagerEmail { get; set; }


    // Relationships

    public List<GraphGroupModel> Groups { get; set; } = [];
}
