using Domain.Entities;

namespace Api.Repositories.Contracts;

public interface IProblemTypeRepository
{
    Task<IReadOnlyList<ProblemType>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProblemType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
