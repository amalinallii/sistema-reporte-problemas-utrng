namespace Api.Storage;

/// <summary>
/// Resultado de guardar un archivo. Expone la ruta relativa (para persistir en
/// la base de datos) y la URL pública (para consumir desde el frontend).
/// </summary>
public sealed class StoredMedia
{
    public string RelativePath { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public MediaCategory Category { get; init; }
}
