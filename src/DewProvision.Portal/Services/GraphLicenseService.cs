using Microsoft.Graph;

namespace DewProvision.Portal.Services;

public sealed class GraphLicenseService : IGraphLicenseService
{
    private readonly GraphServiceClient _graphClient;

    public GraphLicenseService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<IReadOnlyList<GraphLicenseModel>> GetLicensesAsync()
    {
        var results = new List<GraphLicenseModel>();

        var response = await _graphClient.SubscribedSkus.GetAsync();

        if (response?.Value is null)
            return results;

        foreach (var sku in response.Value)
        {
            results.Add(new GraphLicenseModel
            {
                SkuId = sku.SkuId?.ToString() ?? string.Empty,
                SkuPartNumber = sku.SkuPartNumber ?? string.Empty,
                DisplayName = GetFriendlyLicenseName(sku.SkuPartNumber),
                ServicePlans = []
            });
        }

        return results.OrderBy(x => x.DisplayName).ToList();
    }

    public async Task<IReadOnlyList<GraphLicenseModel>> GetUserLicensesAsync(string userId)
    {
        var results = new List<GraphLicenseModel>();

        var user = await _graphClient.Users[userId].GetAsync(config =>
        {
            config.QueryParameters.Select = ["assignedLicenses"];
        });

        if (user?.AssignedLicenses is null)
            return results;

        foreach (var license in user.AssignedLicenses)
        {
            results.Add(new GraphLicenseModel
            {
                SkuId = license.SkuId?.ToString() ?? string.Empty,
                SkuPartNumber = license.SkuId?.ToString() ?? string.Empty,
                DisplayName = license.SkuId?.ToString() ?? "Unknown License",
                ServicePlans = []
            });
        }

        return results;
    }

    private static string GetFriendlyLicenseName(string? sku)
    {
        return sku switch
        {
            "ENTERPRISEPACK" => "Microsoft 365 E3",
            "ENTERPRISEPREMIUM" => "Microsoft 365 E5",
            "Microsoft_365_Copilot" => "Microsoft 365 Copilot",
            "POWER_BI_STANDARD" => "Power BI Standard",
            "POWER_BI_PRO" => "Power BI Pro",
            "FLOW_FREE" => "Power Automate Free",
            "TEAMS_PREMIUM" => "Teams Premium",
            "MCOEV" => "Teams Phone",
            "SPB" => "Microsoft 365 Business Premium",
            "O365_BUSINESS_PREMIUM" => "Microsoft 365 Business Standard",
            "RMSBASIC" => "Azure Rights Management",
            _ => sku ?? "Unknown License"
        };
    }
}


