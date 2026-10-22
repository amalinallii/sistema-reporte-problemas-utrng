using Microsoft.EntityFrameworkCore;

namespace Api.Common.Pagination;

public static class PaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(request.Skip)
            .Take(request.SafePageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<T>.Create(items, request.SafePage, request.SafePageSize, totalCount);
    }
}
