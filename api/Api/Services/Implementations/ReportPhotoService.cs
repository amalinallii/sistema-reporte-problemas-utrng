using Api.Common.Errors;
using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;
using Domain.Entities;

namespace Api.Services.Implementations;

public class ReportPhotoService : IReportPhotoService
{
    private readonly IReportPhotoRepository repository;
    private readonly ReportPhotoMapper mapper;

    public ReportPhotoService(IReportPhotoRepository repository, ReportPhotoMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<ReportPhotoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var photos = await repository.GetAllAsync(cancellationToken);
        return photos.Select(mapper.ToDto).ToList();
    }

    public async Task<IReadOnlyList<ReportPhotoDto>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default)
    {
        var photos = await repository.GetByReportIdAsync(reportId, cancellationToken);
        return photos.Select(mapper.ToDto).ToList();
    }

    public async Task<ReportPhotoDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var photo = await repository.GetByIdAsync(id, cancellationToken);
        return photo is null ? null : mapper.ToDto(photo);
    }

    public async Task<ReportPhotoDto> CreateAsync(CreateReportPhotoRequest request, CancellationToken cancellationToken = default)
    {
        var photo = mapper.ToEntity(request);
        photo.Id = Guid.NewGuid();
        photo.UploadedAt = DateTime.UtcNow;

        await repository.AddAsync(photo, cancellationToken);
        return mapper.ToDto(photo);
    }

    public async Task<ReportPhotoDto> UpdateAsync(Guid id, UpdateReportPhotoRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw ApiException.NotFound();
        }

        if (request.Url is not null)
        {
            existing.Url = request.Url;
        }

        if (request.Type.HasValue)
        {
            existing.Type = request.Type.Value;
        }

        await repository.UpdateAsync(existing, cancellationToken);
        return mapper.ToDto(existing);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw ApiException.NotFound();
        }
    }
}