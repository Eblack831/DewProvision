namespace DewProvision.Portal.Services;

public sealed class GraphGroupModel
{
    public string Id { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string GroupType { get; set; } = string.Empty;

    public bool IsMicrosoft365Group { get; set; }

    public bool IsSecurityGroup { get; set; }

    public bool IsMailEnabled { get; set; }

    public string Mail { get; set; } = string.Empty;
}
