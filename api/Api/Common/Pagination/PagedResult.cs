namespace Api.Common.Pagination;

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }

    public bool HasPrevious => Page > 1;

    public bool HasNext => Page < TotalPages;

    public static PagedResult<T> Create(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        var safePage = page < 1 ? PaginationRequest.DefaultPage : page;
        var safePageSize = pageSize < 1
            ? PaginationRequest.DefaultPageSize
            : Math.Min(pageSize, PaginationRequest.MaxPageSize);
        var totalPages = (int)Math.Ceiling(totalCount / (double)safePageSize);

        return new PagedResult<T>
        {
            Items = items,
            Page = safePage,
            PageSize = safePageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
}
