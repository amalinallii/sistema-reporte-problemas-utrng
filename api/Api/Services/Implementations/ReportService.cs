using Api.Common.Errors;
using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;
using Domain.Entities;
using Domain.Enums;

namespace Api.Services.Implementations;

public class ReportService : IReportService
{
    private const int MaxPhotos = 5;

    private readonly IReportRepository reportRepository;
    private readonly ILocationRepository locationRepository;
    private readonly IProblemTypeRepository problemTypeRepository;
    private readonly ReportMapper mapper;

    public ReportService(
        IReportRepository reportRepository,
        ILocationRepository locationRepository,
        IProblemTypeRepository problemTypeRepository,
        ReportMapper mapper)
    {
        this.reportRepository = reportRepository;
        this.locationRepository = locationRepository;
        this.problemTypeRepository = problemTypeRepository;
        this.mapper = mapper;
    }

    public async Task<ReportDto> CreateAsync(
        Guid reporterId,
        CreateReportRequest request,
        CancellationToken cancellationToken = default)
    {
        if (reporterId == Guid.Empty)
        {
            throw ApiException.Unauthorized();
        }

        if (request.LocationId == Guid.Empty)
        {
            throw ApiException.BadRequest("La ubicación es obligatoria.");
        }

        if (request.ProblemTypeId == Guid.Empty)
        {
            throw ApiException.BadRequest("El tipo de problema es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw ApiException.BadRequest("La descripción es obligatoria.");
        }

        if (request.Photos is null || request.Photos.Count == 0)
        {
            throw ApiException.BadRequest("Adjunta al menos una fotografía.");
        }

        if (request.Photos.Count > MaxPhotos)
        {
            throw ApiException.BadRequest($"Solo se permiten hasta {MaxPhotos} fotografías.");
        }

        if (request.Photos.Any(photo => string.IsNullOrWhiteSpace(photo.Url)))
        {
            throw ApiException.BadRequest("Todas las fotografías deben tener una URL.");
        }

        if (!await locationRepository.ExistsAsync(request.LocationId, cancellationToken))
        {
            throw ApiException.BadRequest("La ubicación seleccionada no existe.");
        }

        ProblemType? problemType = await problemTypeRepository.GetByIdAsync(
            request.ProblemTypeId,
            cancellationToken);

        if (problemType is null || !problemType.Active || !problemType.Specialty.Active)
        {
            throw ApiException.BadRequest("El tipo de problema seleccionado no está disponible.");
        }

        var now = DateTime.UtcNow;
        var report = new Report
        {
            Id = Guid.NewGuid(),
            ReporterId = reporterId,
            LocationId = request.LocationId,
            ProblemTypeId = problemType.Id,
            SpecialtyId = problemType.SpecialtyId,
            Description = request.Description.Trim(),
            Status = StatusEnum.Pendiente,
            Priority = problemType.DefaultPriority,
            CreatedAt = now
        };

        foreach (CreateReportPhotoItem photo in request.Photos)
        {
            report.ReportPhotos.Add(new ReportPhoto
            {
                Id = Guid.NewGuid(),
                ReportId = report.Id,
                Url = photo.Url.Trim(),
                Type = photo.Type,
                UploadedAt = now
            });
        }

        report.ReportHistories.Add(new ReportHistory
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            UserId = reporterId,
            ActionType = ActionTypeEnum.Created,
            NewStatus = StatusEnum.Pendiente,
            CommentText = "Reporte creado.",
            ChangedAt = now
        });

        await reportRepository.AddAsync(report, cancellationToken);

        Report? created = await reportRepository.GetByIdAsync(report.Id, cancellationToken);
        if (created is null)
        {
            throw ApiException.UnprocessableEntity("No se pudo recuperar el reporte creado.");
        }

        return mapper.ToDto(created);
    }

    public async Task<ReportDto?> GetByIdAsync(
        Guid id,
        Guid requesterId,
        bool canViewAll,
        CancellationToken cancellationToken = default)
    {
        Report? report = await reportRepository.GetByIdAsync(id, cancellationToken);
        if (report is null)
        {
            return null;
        }

        if (!canViewAll && report.ReporterId != requesterId)
        {
            throw ApiException.Forbidden();
        }

        return mapper.ToDto(report);
    }

    public async Task<IReadOnlyList<ReportDto>> GetAllAsync(
        Guid requesterId,
        bool canViewAll,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Report> reports = canViewAll
            ? await reportRepository.GetAllAsync(cancellationToken)
            : await reportRepository.GetByReporterIdAsync(requesterId, cancellationToken);

        return reports.Select(mapper.ToDto).ToList();
    }
}
