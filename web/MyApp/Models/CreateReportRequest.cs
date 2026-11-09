namespace MyApp.Models;

/// <summary>
/// Cuerpo de <c>POST /api/reports</c>. Las fotos se envían por separado a
/// <c>POST /api/media/Evidence</c> y aquí solo viaja su URL publica.
/// </summary>
public sealed class CreateReportRequest
{
    public Guid LocationId { get; init; }

    public Guid ProblemTypeId { get; init; }

    public string Description { get; init; } = string.Empty;

    public IReadOnlyList<CreateReportPhotoRequest> Photos { get; init; } = [];
}

/// <summary>Referencia a una foto ya guardada en el almacenamiento de medios.</summary>
public sealed class CreateReportPhotoRequest
{
    public string Url { get; init; } = string.Empty;

    public ReportPhotoTypeEnum Type { get; init; } = ReportPhotoTypeEnum.Evidence;
}
