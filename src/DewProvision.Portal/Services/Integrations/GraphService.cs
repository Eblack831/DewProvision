using Microsoft.Graph;

namespace DewProvision.Portal.Services.Integrations;

public sealed class GraphService
{
    private readonly GraphServiceClient _graph;

    public GraphService(
        GraphServiceClient graph)
    {
        _graph = graph;
    }

    public GraphServiceClient Client
        => _graph;
}
