namespace Api.Storage;

/// <summary>
/// Configuración del almacenamiento de medios. Se enlaza desde la sección
/// <c>MediaStorage</c> de appsettings.
/// </summary>
public sealed class MediaStorageOptions
{
    public const string SectionName = "MediaStorage";

    /// <summary>
    /// Carpeta raíz donde se guardan los archivos. Si es relativa se resuelve
    /// contra el directorio de contenido de la API.
    /// </summary>
    public string RootPath { get; set; } = "Media";

    /// <summary>Ruta pública bajo la que se sirven los archivos.</summary>
    public string RequestPath { get; set; } = "/media";

    /// <summary>Tamaño máximo permitido por archivo, en bytes.</summary>
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;

    /// <summary>Extensiones permitidas (incluyendo el punto).</summary>
    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];

    /// <summary>
    /// Resuelve la carpeta raíz absoluta a partir del directorio de contenido
    /// de la aplicación. Compartido por el almacenamiento y el middleware de
    /// archivos estáticos para que ambos apunten al mismo lugar.
    /// </summary>
    public string ResolveRootPath(string contentRootPath)
        => Path.IsPathRooted(RootPath)
            ? Path.GetFullPath(RootPath)
            : Path.GetFullPath(Path.Combine(contentRootPath, RootPath));
}
