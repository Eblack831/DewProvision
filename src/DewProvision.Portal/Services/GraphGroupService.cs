using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace DewProvision.Portal.Services;

public sealed class GraphGroupService : IGraphGroupService
{
    private readonly GraphServiceClient _graphClient;

    public GraphGroupService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }

    public async Task<IReadOnlyList<GraphGroupModel>> GetGroupsAsync()
    {
        var groups = new List<GraphGroupModel>();

        var response = await _graphClient.Groups.GetAsync();

        if (response?.Value is null)
            return groups;

        foreach (var group in response.Value)
        {
            groups.Add(new GraphGroupModel
            {
                Id = group.Id ?? string.Empty,
                DisplayName = group.DisplayName ?? string.Empty,
                Mail = group.Mail ?? string.Empty,
                IsMailEnabled = group.MailEnabled ?? false,
                IsMicrosoft365Group =
                    group.GroupTypes?.Contains("Unified") == true,
                IsSecurityGroup =
                    group.SecurityEnabled ?? false,
                GroupType =
                    group.GroupTypes?.Contains("Unified") == true
                    ? "Microsoft 365 Group"
                    : "Security Group"
            });
        }

        return groups.OrderBy(x => x.DisplayName).ToList();
    }

    public async Task<IReadOnlyList<GraphGroupModel>> GetUserGroupsAsync(string userId)
    {
        var groups = new List<GraphGroupModel>();

        var response = await _graphClient.Users[userId]
            .TransitiveMemberOf
            .GetAsync();

        if (response?.Value is null)
            return groups;

        foreach (var directoryObject in response.Value)
        {
            if(directoryObject is Group group)
            {
                groups.Add(new GraphGroupModel
                {
                    Id = group.Id ?? string.Empty,
                    DisplayName = group.DisplayName ?? string.Empty,
                    GroupType = group.MailEnabled == true
                        ? "Microsoft 365 Group"
                        : "Security Group"
                });
            }
        }

        return groups.OrderBy(x => x.DisplayName).ToList();
    }
}
