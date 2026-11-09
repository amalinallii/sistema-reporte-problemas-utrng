namespace MyApp.Models;

/// <summary>
/// Foto lista para enviarse con el reporte. El <see cref="DataUrl"/> es la
/// vista previa local y conserva los bytes de la imagen en base64.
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

    /// <summary>
    /// Decodifica el contenido de la foto desde el data URL para enviarlo a
    /// la API como multipart. Lanza <see cref="InvalidOperationException"/> si
    /// la foto no tiene el formato esperado.
    /// </summary>
    public byte[] ReadContent()
    {
        const string marker = ";base64,";
        var markerIndex = DataUrl.IndexOf(marker, StringComparison.OrdinalIgnoreCase);

        if (markerIndex < 0)
        {
            throw new InvalidOperationException(
                $"La foto «{Name}» no contiene datos en formato base64.");
        }

        var payload = DataUrl[(markerIndex + marker.Length)..];

        return Convert.FromBase64String(payload);
    }

    /// <summary>Convierte bytes a una etiqueta corta (KB o MB).</summary>
    public static string FormatSize(long bytes)
        => bytes >= 1024 * 1024
            ? $"{bytes / (1024d * 1024d):0.#} MB"
            : $"{Math.Max(1, bytes / 1024d):0} KB";
}
