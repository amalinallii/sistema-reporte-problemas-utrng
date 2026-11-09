using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Api.DTOs;

public sealed class NotificationDto
{
    public Guid Id { get; init; }

    public Guid UserId { get; init; }

    public Guid ReportId { get; init; }

    public string Message { get; init; } = string.Empty;

    public NotificationTypeEnum Type { get; init; }

    public bool Read { get; init; }

    public DateTime? ReadAt { get; init; }

    public DateTime CreatedAt { get; init; }
}

public sealed class CreateNotificationRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public Guid UserId { get; init; }

    [Required(ErrorMessage = "El reporte es obligatorio.")]
    public Guid ReportId { get; init; }

    [Required(ErrorMessage = "El mensaje es obligatorio.")]
    [StringLength(500, ErrorMessage = "El mensaje no debe superar los 500 caracteres.")]
    public string Message { get; init; } = string.Empty;

    public NotificationTypeEnum Type { get; init; }
}

public sealed class UpdateNotificationRequest
{
    [StringLength(500, ErrorMessage = "El mensaje no debe superar los 500 caracteres.")]
    public string? Message { get; init; }

    public NotificationTypeEnum? Type { get; init; }

    public bool? Read { get; init; }
}