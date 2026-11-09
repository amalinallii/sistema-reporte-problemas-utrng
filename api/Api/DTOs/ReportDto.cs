using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Api.DTOs;

public sealed class ReportDto
{
    public Guid Id { get; init; }

    public int TicketNumber { get; init; }

    public Guid ReporterId { get; init; }

    public Guid LocationId { get; init; }

    public string? LocationDescription { get; init; }

    public Guid ProblemTypeId { get; init; }

    public string ProblemTypeName { get; init; } = string.Empty;

    public Guid SpecialtyId { get; init; }

    public string SpecialtyName { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public StatusEnum Status { get; init; }

    public PriorityEnum Priority { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }

    public DateTime? ClosedAt { get; init; }

    public DateTime? CancelledAt { get; init; }

    public Guid? CancelledBy { get; init; }

    public IReadOnlyList<ReportPhotoDto> Photos { get; init; } = [];
}

public sealed class CreateReportRequest
{
    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    public Guid LocationId { get; init; }

    [Required(ErrorMessage = "El tipo de problema es obligatorio.")]
    public Guid ProblemTypeId { get; init; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(2000, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 2000 caracteres.")]
    public string Description { get; init; } = string.Empty;

    [Required(ErrorMessage = "Adjunta al menos una fotografía.")]
    public IReadOnlyList<CreateReportPhotoItem> Photos { get; init; } = [];
}

public sealed class CreateReportPhotoItem
{
    [Required(ErrorMessage = "La URL de la foto es obligatoria.")]
    [StringLength(500, ErrorMessage = "La URL de la foto no debe superar los 500 caracteres.")]
    public string Url { get; init; } = string.Empty;

    public ReportPhotoTypeEnum Type { get; init; } = ReportPhotoTypeEnum.Evidence;
}
