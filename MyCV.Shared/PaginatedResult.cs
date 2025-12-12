namespace MyCV.Shared;

public class PaginatedResult<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public static PaginatedResult<T> Create(IEnumerable<T> items, int page, int pageSize, int totalCount)
    {
        return new PaginatedResult<T>
        {
            Items = items.ToArray(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}

