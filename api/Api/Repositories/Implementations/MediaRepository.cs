using Api.Repositories.Contracts;
using Api.Storage;
using Api.Storage.Contracts;

namespace Api.Repositories.Implementations;

/// <summary>
/// Implementación del repositorio de medios sobre el almacenamiento configurado.
/// La ubicación física queda detrás de <see cref="IMediaStorage"/>.
/// </summary>
public class MediaRepository : IMediaRepository
{
    private readonly IMediaStorage storage;

    public MediaRepository(IMediaStorage storage)
    {
        this.storage = storage;
    }

    public Task<StoredMedia> SaveAsync(
        MediaCategory category,
        Stream content,
        string originalFileName,
        long length,
        CancellationToken cancellationToken = default)
        => storage.SaveAsync(category, content, originalFileName, length, cancellationToken);

    public Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
        => storage.DeleteAsync(relativePath, cancellationToken);

    public bool Exists(string relativePath) => storage.Exists(relativePath);
}
