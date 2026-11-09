using Api.Common.Pagination;
using Domain.Entities;

namespace Api.Repositories.Contracts;

public interface ILocationRepository
{
    Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<Location>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Guid> AddAsync(Location location, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
