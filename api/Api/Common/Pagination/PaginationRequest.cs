namespace Api.Common.Pagination;

public sealed class PaginationRequest
{
    public const int DefaultPage = 1;

    public const int DefaultPageSize = 20;

    public const int MaxPageSize = 100;

    public int Page { get; init; } = DefaultPage;

    public int PageSize { get; init; } = DefaultPageSize;

    public int SafePage => Page < 1 ? DefaultPage : Page;

    public int SafePageSize => PageSize < 1 ? DefaultPageSize : Math.Min(PageSize, MaxPageSize);

    public int Skip => (SafePage - 1) * SafePageSize;
}
