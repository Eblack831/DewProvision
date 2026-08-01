using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class OnboardingRequestStore
{
    private readonly List<OnboardingRequest> _requests = [];


    public IReadOnlyList<OnboardingRequest> GetAll()
    {
        return _requests;
    }


    public OnboardingRequest Add(OnboardingRequest request)
    {
        _requests.Add(request);

        return request;
    }


    public OnboardingRequest? Get(Guid id)
    {
        return _requests
            .FirstOrDefault(x => x.Id == id);
    }
}
