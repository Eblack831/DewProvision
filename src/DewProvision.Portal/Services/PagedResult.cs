namespace DewProvision.Portal.Services;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => (Page * PageSize) < TotalCount;
}
