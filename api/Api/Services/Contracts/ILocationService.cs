using Api.Common.Pagination;
using Api.DTOs;

namespace Api.Services.Contracts;

public interface ILocationService
{
    Task<IReadOnlyList<LocationDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<LocationDto>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<LocationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<LocationDto> CreateAsync(CreateLocationRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
