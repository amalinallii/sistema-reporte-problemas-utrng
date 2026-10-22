using System.Text.Json.Serialization;

namespace Api.Common.Errors;

public sealed class ErrorResponse
{
    public int StatusCode { get; init; }

    public string Message { get; init; } = string.Empty;

    public string? TraceId { get; init; }

    /// <summary>
    /// Errores por campo cuando la respuesta viene de una validacion de modelo.
    /// Se omite del JSON cuando no hay errores de ese tipo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }
}
