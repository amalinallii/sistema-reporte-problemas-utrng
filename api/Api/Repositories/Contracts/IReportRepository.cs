using Domain.Entities;

namespace Api.Repositories.Contracts;

public interface IReportRepository
{
    Task<IReadOnlyList<Report>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Report>> GetByReporterIdAsync(Guid reporterId, CancellationToken cancellationToken = default);

    Task<Report?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Guid> AddAsync(Report report, CancellationToken cancellationToken = default);
}
