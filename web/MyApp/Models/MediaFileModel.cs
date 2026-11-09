namespace MyApp.Models;

/// <summary>
/// Categorias aceptadas por <c>POST /api/media/{category}</c>. El nombre del
/// valor debe coincidir con el enum del backend.
/// </summary>
public enum MediaCategory
{
    Location = 1,
    Report = 2,
    Evidence = 3
}

/// <summary>
/// Archivo de medios ya guardado por la API. <see cref="RelativePath"/> se usa
/// para borrarlo si el reporte no llega a crearse.
/// </summary>
public sealed class MediaFileModel
{
    public string RelativePath { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public MediaCategory Category { get; set; }
}
