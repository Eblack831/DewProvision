namespace DewProvision.Portal.Services;

public interface IGraphGroupService
{
    Task<IReadOnlyList<GraphGroupModel>> GetGroupsAsync();

    Task<IReadOnlyList<GraphGroupModel>> GetUserGroupsAsync(string userId);
}
