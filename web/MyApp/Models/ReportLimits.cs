namespace MyApp.Models;

/// <summary>
/// Limites del formulario de reportes. Se centralizan aqui para que la pagina,
/// los componentes y los mensajes de ayuda usen los mismos valores.
/// </summary>
public static class ReportLimits
{
    public const int MaxPhotos = 5;

    public const long MaxPhotoBytes = 5L * 1024 * 1024;

    public const long MaxPhotoTotalBytes = MaxPhotos * MaxPhotoBytes;

    public const int DescriptionMinLength = 20;

    public const int DescriptionMaxLength = 2000;
}
