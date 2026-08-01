namespace DewProvision.Portal.Services;

public sealed class EmployeeSearchModel
{
    public string? Search { get; set; }

    public string? Department { get; set; }

    public string? Office { get; set; }

    public string? JobTitle { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}
