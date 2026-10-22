using Api.Common.Errors;
using Api.Storage.Contracts;
using Microsoft.Extensions.Options;

namespace Api.Storage.Implementations;

/// <summary>
/// Implementación local de <see cref="IMediaStorage"/> que guarda los archivos
/// en disco bajo <c>{ContentRoot}/Media/{Categoria}</c>.
/// </summary>
public sealed class LocalMediaStorage : IMediaStorage
{
    private readonly MediaStorageOptions options;
    private readonly string rootPath;
    private readonly ILogger<LocalMediaStorage> logger;

    public LocalMediaStorage(
        IOptions<MediaStorageOptions> options,
        IWebHostEnvironment environment,
        ILogger<LocalMediaStorage> logger)
    {
        this.options = options.Value;
        this.logger = logger;
        rootPath = this.options.ResolveRootPath(environment.ContentRootPath);
    }

    public async Task<StoredMedia> SaveAsync(
        MediaCategory category,
        Stream content,
        string originalFileName,
        long length,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(category))
        {
            throw ApiException.BadRequest($"La categoría de medios '{category}' no existe.");
        }

        if (length <= 0)
        {
            throw ApiException.BadRequest("El archivo está vacío.");
        }

        if (length > options.MaxFileSizeBytes)
        {
            throw ApiException.BadRequest(
                $"El archivo supera el tamaño máximo de {options.MaxFileSizeBytes / (1024 * 1024)} MB.");
        }

        var extension = Path.GetExtension(originalFileName)?.ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrEmpty(extension) || !options.AllowedExtensions.Contains(extension))
        {
            throw ApiException.BadRequest(
                $"La extensión '{extension}' no está permitida. Usa: {string.Join(", ", options.AllowedExtensions)}.");
        }

        // El nombre lo genera el servidor: nunca se confía en el del cliente,
        // lo que además evita rutas maliciosas.
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var relativePath = $"{category}/{fileName}";
        var categoryPath = Path.Combine(rootPath, category.ToString());
        var fullPath = Path.Combine(categoryPath, fileName);

        Directory.CreateDirectory(categoryPath);

        await using (var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await content.CopyToAsync(target, cancellationToken);
        }

        logger.LogInformation("Medio guardado en {RelativePath} ({Length} bytes)", relativePath, length);

        return new StoredMedia
        {
            RelativePath = relativePath,
            Url = BuildUrl(relativePath),
            SizeBytes = length,
            Category = category
        };
    }

    public Task<bool> DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveFullPath(relativePath);

        if (!File.Exists(fullPath))
        {
            return Task.FromResult(false);
        }

        File.Delete(fullPath);
        logger.LogInformation("Medio eliminado {RelativePath}", relativePath);

        return Task.FromResult(true);
    }

    public bool Exists(string relativePath) => File.Exists(ResolveFullPath(relativePath));

    private string BuildUrl(string relativePath)
        => $"{options.RequestPath.TrimEnd('/')}/{relativePath}";

    private string ResolveFullPath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(rootPath, relativePath));
        var rootWithSeparator = rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? rootPath
            : rootPath + Path.DirectorySeparatorChar;

        // Evita que un path relativo se salga de la carpeta de medios (../../).
        if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            throw ApiException.BadRequest("La ruta del archivo no es válida.");
        }

        return fullPath;
    }
}
