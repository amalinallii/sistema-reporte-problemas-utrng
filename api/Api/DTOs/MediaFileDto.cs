using Api.Storage;

namespace Api.DTOs;

/// <summary>
/// Referencia a un archivo de medios ya guardado.
/// </summary>
public sealed class MediaFileDto
{
    public string RelativePath { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public MediaCategory Category { get; init; }
}
