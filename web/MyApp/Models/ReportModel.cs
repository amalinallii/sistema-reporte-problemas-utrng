namespace MyApp.Models;

public enum ReportStatus
{
    Pendiente = 1,
    Asignado = 2,
    EnProceso = 3,
    Resuelto = 4,
    Cerrado = 5,
    Cancelado = 6
}

public enum ReportPriority
{
    Normal = 1,
    Medium = 2,
    Urgent = 3
}

public sealed class ReportModel
{
    public Guid Id { get; set; }

    public int TicketNumber { get; set; }

    public Guid ReporterId { get; set; }

    public Guid LocationId { get; set; }

    public string? LocationDescription { get; set; }

    public Guid ProblemTypeId { get; set; }

    public string ProblemTypeName { get; set; } = string.Empty;

    public Guid SpecialtyId { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ReportStatus Status { get; set; }

    public ReportPriority Priority { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public Guid? CancelledBy { get; set; }

    public IReadOnlyList<ReportPhotoModel> Photos { get; set; } = [];
}
