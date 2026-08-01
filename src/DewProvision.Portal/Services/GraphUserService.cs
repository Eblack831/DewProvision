using DewProvision.Portal.Models;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace DewProvision.Portal.Services;

public sealed class GraphUserService : IGraphUserService
{
    private readonly GraphServiceClient _graphClient;

    public GraphUserService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<GraphUserModel> GetCurrentUserAsync()
    {
        var me = await _graphClient.Me.GetAsync(config =>
        {
            config.QueryParameters.Select =
            [
                "id",
                "displayName",
                "mail",
                "userPrincipalName",
                "department",
                "jobTitle",
                "officeLocation"
            ];
        });

        return MapUser(me);
    }

    public async Task<IReadOnlyList<GraphUserModel>> GetUsersAsync()
    {
        var users = new List<GraphUserModel>();

        var response = await _graphClient.Users.GetAsync(config =>
        {
            config.QueryParameters.Top = 999;
            config.QueryParameters.Select =
            [
                "id",
                "displayName",
                "mail",
                "userPrincipalName",
                "department",
                "jobTitle",
                "officeLocation"
            ];
        });

        while (response is not null)
        {
            if (response.Value is not null)
            {
                users.AddRange(response.Value.Select(MapUser));
            }

            if (string.IsNullOrWhiteSpace(response.OdataNextLink))
                break;

            response = await _graphClient.Users
                .WithUrl(response.OdataNextLink)
                .GetAsync();
        }

        return users
            .OrderBy(x => x.DisplayName)
            .ToList();
    }

    public async Task<GraphUserModel?> GetUserAsync(string id)
    {
        var user = await _graphClient.Users[id].GetAsync(config =>
        {
            config.QueryParameters.Select =
            [
                "id",
                "displayName",
                "mail",
                "userPrincipalName",
                "department",
                "jobTitle",
                "officeLocation"
            ];
        });

        if (user is null)
            return null;

        var model = MapUser(user);

        try
        {
            var manager = await _graphClient.Users[id].Manager.GetAsync();

            if (manager is User managerUser)
            {
                model.ManagerId = managerUser.Id;
                model.ManagerName = managerUser.DisplayName;
                model.ManagerEmail = managerUser.Mail ?? managerUser.UserPrincipalName;
            }
        }
        catch
        {
            // User has no manager or access denied.
        }

        return model;
    }

    public async Task<IReadOnlyList<GraphUserModel>> GetDirectReportsAsync(string userId)
    {
        var reports = new List<GraphUserModel>();

        var response = await _graphClient.Users[userId]
            .DirectReports
            .GetAsync();

        if (response?.Value is null)
            return reports;

        foreach (var obj in response.Value)
        {
            if (obj is User user)
            {
                reports.Add(MapUser(user));
            }
        }

        return reports
            .OrderBy(x => x.DisplayName)
            .ToList();
    }


    public async Task<string> CreateUserAsync(OnboardingRequest request)
    {
        await Task.CompletedTask;

        throw new NotSupportedException("Graph user provisioning is not yet enabled. Complete Organization selection and UsernameService first.");
    }
    private static GraphUserModel MapUser(User? user)
    {
        return new GraphUserModel
        {
            Id = user?.Id ?? string.Empty,
            DisplayName = user?.DisplayName ?? string.Empty,
            Email = user?.Mail ?? user?.UserPrincipalName ?? string.Empty,
            UserPrincipalName = user?.UserPrincipalName ?? string.Empty,
            Department = user?.Department ?? string.Empty,
            JobTitle = user?.JobTitle ?? string.Empty,
            OfficeLocation = user?.OfficeLocation ?? string.Empty
        };
    }
}



