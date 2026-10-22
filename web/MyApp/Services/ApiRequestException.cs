using System.Net;

namespace MyApp.Services;

/// <summary>
/// Error devuelto por la API. A diferencia de <see cref="HttpRequestException"/>,
/// conserva el mensaje personalizado, el trace id y los errores por campo.
/// </summary>
public sealed class ApiRequestException : Exception
{
    public ApiRequestException(
        HttpStatusCode statusCode,
        string message,
        string? traceId = null,
        IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        TraceId = traceId;
        Errors = errors is null
            ? new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string[]>(errors, StringComparer.OrdinalIgnoreCase);
    }

    public HttpStatusCode StatusCode { get; }

    public string? TraceId { get; }

    public IReadOnlyDictionary<string, string[]> Errors { get; }

    /// <summary>Primer mensaje de validacion para el campo indicado, si existe.</summary>
    public string? GetFieldError(string fieldName)
        => Errors.TryGetValue(fieldName, out var messages)
            ? messages.FirstOrDefault()
            : null;
}
