using Api.Storage;

namespace Api.Repositories.Contracts;

/// <summary>
/// Repositorio de medios. Centraliza el acceso al almacenamiento de archivos
/// para que los controladores no dependan directamente de la infraestructura.
/// </summary>
public interface IMediaRepository
{
    Task<StoredMedia> SaveAsync(
        MediaCategory category,
        Stream content,
        string originalFileName,
        long length,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default);

    bool Exists(string relativePath);
}
