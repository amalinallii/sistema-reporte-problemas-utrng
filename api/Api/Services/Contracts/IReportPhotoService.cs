using Api.DTOs;

namespace Api.Services.Contracts;

public interface IReportPhotoService
{
    Task<IReadOnlyList<ReportPhotoDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReportPhotoDto>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default);

    Task<ReportPhotoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ReportPhotoDto> CreateAsync(CreateReportPhotoRequest request, CancellationToken cancellationToken = default);

    Task<ReportPhotoDto> UpdateAsync(Guid id, UpdateReportPhotoRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}