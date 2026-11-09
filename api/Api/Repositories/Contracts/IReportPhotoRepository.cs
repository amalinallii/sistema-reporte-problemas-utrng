using Domain.Entities;

namespace Api.Repositories.Contracts;

public interface IReportPhotoRepository
{
    Task<IReadOnlyList<ReportPhoto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReportPhoto>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default);

    Task<ReportPhoto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Guid> AddAsync(ReportPhoto photo, CancellationToken cancellationToken = default);

    Task UpdateAsync(ReportPhoto photo, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}