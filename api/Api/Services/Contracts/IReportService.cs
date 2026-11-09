using Api.DTOs;

namespace Api.Services.Contracts;

public interface IReportService
{
    Task<ReportDto> CreateAsync(
        Guid reporterId,
        CreateReportRequest request,
        CancellationToken cancellationToken = default);

    Task<ReportDto?> GetByIdAsync(
        Guid id,
        Guid requesterId,
        bool canViewAll,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReportDto>> GetAllAsync(
        Guid requesterId,
        bool canViewAll,
        CancellationToken cancellationToken = default);
}
