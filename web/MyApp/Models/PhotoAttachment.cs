namespace MyApp.Models;

/// <summary>
/// Foto lista para enviarse con el reporte. El <see cref="DataUrl"/> es la
/// vista previa local; todavia no viaja a la API.
/// </summary>
public sealed record PhotoAttachment(
    Guid Id,
    string Name,
    string ContentType,
    long Size,
    string DataUrl)
{
    /// <summary>Tamano legible para la interfaz.</summary>
    public string SizeText => FormatSize(Size);

    /// <summary>Convierte bytes a una etiqueta corta (KB o MB).</summary>
    public static string FormatSize(long bytes)
        => bytes >= 1024 * 1024
            ? $"{bytes / (1024d * 1024d):0.#} MB"
            : $"{Math.Max(1, bytes / 1024d):0} KB";
}
