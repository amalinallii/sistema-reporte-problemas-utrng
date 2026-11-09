using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Api.DTOs;

public sealed class ReportPhotoDto
{
    public Guid Id { get; init; }

    public Guid ReportId { get; init; }

    public string Url { get; init; } = string.Empty;

    public ReportPhotoTypeEnum Type { get; init; }

    public DateTime UploadedAt { get; init; }
}

public sealed class CreateReportPhotoRequest
{
    [Required(ErrorMessage = "El reporte es obligatorio.")]
    public Guid ReportId { get; init; }

    [Required(ErrorMessage = "La URL es obligatoria.")]
    [StringLength(500, ErrorMessage = "La URL no debe superar los 500 caracteres.")]
    public string Url { get; init; } = string.Empty;

    public ReportPhotoTypeEnum Type { get; init; }
}

public sealed class UpdateReportPhotoRequest
{
    [StringLength(500, ErrorMessage = "La URL no debe superar los 500 caracteres.")]
    public string? Url { get; init; }

    public ReportPhotoTypeEnum? Type { get; init; }
}