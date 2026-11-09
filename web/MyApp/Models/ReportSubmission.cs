namespace MyApp.Models;

/// <summary>
/// Datos necesarios para registrar un reporte. Las fotos se suben antes de
/// crear el reporte; el servicio se encarga de ese orden.
/// </summary>
public sealed class ReportSubmissionRequest
{
    public Guid LocationId { get; init; }

    public Guid ProblemTypeId { get; init; }

    public string Description { get; init; } = string.Empty;

    public IReadOnlyList<PhotoAttachment> Photos { get; init; } = [];
}

/// <summary>Avance del envio para mostrarlo en la interfaz.</summary>
public sealed record ReportSubmissionProgress(int Current, int Total, string Message);

/// <summary>Resultado del envio, con los errores por campo que devuelve la API.</summary>
public sealed class ReportSubmissionResult
{
    private static readonly IReadOnlyDictionary<string, string[]> EmptyErrors =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

    public bool Success { get; init; }

    public ReportModel? Report { get; init; }

    public string? ErrorMessage { get; init; }

    public IReadOnlyDictionary<string, string[]> FieldErrors { get; init; } = EmptyErrors;

    /// <summary>
    /// True cuando la peticion de creacion ya salio y pudo haberse registrado
    /// aunque la respuesta no llegara. En ese caso no se borran las evidencias.
    /// </summary>
    public bool ReportMayHaveBeenCreated { get; init; }

    public string? GetFieldError(string fieldName)
        => FieldErrors.TryGetValue(fieldName, out var messages)
            ? messages.FirstOrDefault()
            : null;

    public static ReportSubmissionResult Ok(ReportModel report) => new()
    {
        Success = true,
        Report = report
    };

    public static ReportSubmissionResult Fail(
        string message,
        IReadOnlyDictionary<string, string[]>? fieldErrors = null,
        bool reportMayHaveBeenCreated = false) => new()
    {
        ErrorMessage = message,
        FieldErrors = fieldErrors is null
            ? EmptyErrors
            : new Dictionary<string, string[]>(fieldErrors, StringComparer.OrdinalIgnoreCase),
        ReportMayHaveBeenCreated = reportMayHaveBeenCreated
    };
}
