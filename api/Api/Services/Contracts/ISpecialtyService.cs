using Api.Common.Pagination;
using Api.DTOs;

namespace Api.Services.Contracts;

public interface ISpecialtyService
{
    Task<IReadOnlyList<SpecialtyDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<SpecialtyDto>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<SpecialtyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SpecialtyDto> CreateAsync(CreateSpecialtyRequest request, CancellationToken cancellationToken = default);

    Task<SpecialtyDto> UpdateAsync(Guid id, UpdateSpecialtyRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}