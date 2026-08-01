using DewProvision.Portal.Models;

namespace DewProvision.Portal.Data;

public sealed class OrganizationStore
{
    private readonly List<Organization> _organizations =
    [
        new()
        {
            Name = "Dewpoint",
            PrimaryDomain = "dewpoint.com",
            UsernameFormat = "FirstInitialLastName"
        }
    ];

    public IReadOnlyList<Organization> GetAll()
        => _organizations;

    public Organization? Get(Guid id)
        => _organizations.FirstOrDefault(x => x.Id == id);

    public void Add(Organization organization)
        => _organizations.Add(organization);
}
