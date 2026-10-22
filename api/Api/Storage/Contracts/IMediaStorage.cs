namespace Api.Storage.Contracts;

using Api.Storage;

/// <summary>
/// Abstracción del almacenamiento de archivos. La API depende de este contrato,
/// no de una ubicación física concreta: cambiar a Azure Blob, S3 o una carpeta
/// distinta solo requiere otra implementación y ajustar el registro en DI.
/// </summary>
public interface IMediaStorage
{
    /// <summary>
    /// Guarda un archivo en la categoría indicada y devuelve sus referencias.
    /// Lanza <c>ApiException</c> si la categoría, la extensión o el tamaño no son válidos.
    /// </summary>
    Task<StoredMedia> SaveAsync(
        MediaCategory category,
        Stream content,
        string originalFileName,
        long length,
        CancellationToken cancellationToken = default);

    /// <summary>Elimina un archivo por su ruta relativa. Devuelve false si no existía.</summary>
    Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default);

    /// <summary>Indica si existe un archivo con esa ruta relativa.</summary>
    bool Exists(string relativePath);
}
