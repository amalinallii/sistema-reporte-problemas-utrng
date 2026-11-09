using Api.Common.Pagination;
using Domain.Entities;

namespace Api.Repositories.Contracts;

public interface ISpecialtyRepository
{
    Task<IReadOnlyList<Specialty>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<Specialty>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Specialty?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default);

    Task<Guid> AddAsync(Specialty specialty, CancellationToken cancellationToken = default);

    Task UpdateAsync(Specialty specialty, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}