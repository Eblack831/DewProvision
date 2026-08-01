using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public interface IGraphUserService
{
    Task<GraphUserModel> GetCurrentUserAsync();

    Task<IReadOnlyList<GraphUserModel>> GetUsersAsync();

    Task<GraphUserModel?> GetUserAsync(string id);

    Task<IReadOnlyList<GraphUserModel>> GetDirectReportsAsync(string userId);

    Task<string> CreateUserAsync(OnboardingRequest request);
}
