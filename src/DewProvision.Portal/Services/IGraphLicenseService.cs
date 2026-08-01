namespace DewProvision.Portal.Services;

public interface IGraphLicenseService
{
    Task<IReadOnlyList<GraphLicenseModel>> GetLicensesAsync();

    Task<IReadOnlyList<GraphLicenseModel>> GetUserLicensesAsync(string userId);
}
