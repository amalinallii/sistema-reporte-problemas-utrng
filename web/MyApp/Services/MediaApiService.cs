using System.Net.Http.Headers;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Cliente HTTP del almacenamiento de medios (<c>api/media</c>). Sube las
/// evidencias antes de crear el reporte y permite borrarlas si algo falla.
/// </summary>
public sealed class MediaApiService(HttpClient httpClient)
{
    private const string Resource = "api/media";

    /// <summary>
    /// Sube un archivo a la categoria indicada. El <paramref name="content"/>
    /// se consume y se libera al terminar la peticion.
    /// </summary>
    public async Task<MediaFileModel> UploadAsync(
        MediaCategory category,
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("El nombre del archivo es obligatorio.", nameof(fileName));
        }

        using var form = new MultipartFormDataContent();
        using var fileContent = new StreamContent(content);

        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

        form.Add(fileContent, "file", Path.GetFileName(fileName));

        using var response = await httpClient.PostAsync(
            $"{Resource}/{category}",
            form,
            cancellationToken);

        var media = await ApiResponse.ReadAsync<MediaFileModel>(response, cancellationToken);

        return media
            ?? throw new ApiRequestException(
                response.StatusCode,
                "La API no devolvio los datos del archivo subido.");
    }

    /// <summary>
    /// Intenta borrar un archivo por su ruta relativa. No lanza errores: se
    /// usa para limpiar evidencias huerfanas sin ocultar el error original.
    /// </summary>
    public async Task<bool> TryDeleteAsync(
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        try
        {
            using var response = await httpClient.DeleteAsync(
                $"{Resource}?path={Uri.EscapeDataString(relativePath)}",
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException)
        {
            return false;
        }
    }
}
