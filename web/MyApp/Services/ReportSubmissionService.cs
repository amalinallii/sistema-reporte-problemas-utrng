using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Orquesta el registro de un reporte: sube las fotos como evidencia, crea el
/// reporte y limpia los medios huerfanos si algo falla antes de enviarlo.
/// </summary>
public sealed class ReportSubmissionService(
    MediaApiService media,
    ReportApiService reports)
{
    public async Task<ReportSubmissionResult> SubmitAsync(
        ReportSubmissionRequest request,
        IProgress<ReportSubmissionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var uploaded = new List<MediaFileModel>();
        var reportRequestSent = false;

        try
        {
            for (var index = 0; index < request.Photos.Count; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var photo = request.Photos[index];

                progress?.Report(new ReportSubmissionProgress(
                    index + 1,
                    request.Photos.Count,
                    $"Subiendo foto {index + 1} de {request.Photos.Count}..."));

                using var content = new MemoryStream(photo.ReadContent());

                var mediaFile = await media.UploadAsync(
                    MediaCategory.Evidence,
                    content,
                    photo.Name,
                    photo.ContentType,
                    cancellationToken);

                uploaded.Add(mediaFile);
            }

            cancellationToken.ThrowIfCancellationRequested();

            progress?.Report(new ReportSubmissionProgress(
                request.Photos.Count,
                request.Photos.Count,
                "Registrando el reporte..."));

            var createRequest = new CreateReportRequest
            {
                LocationId = request.LocationId,
                ProblemTypeId = request.ProblemTypeId,
                Description = request.Description,
                Photos = uploaded
                    .Select(file => new CreateReportPhotoRequest
                    {
                        Url = file.Url,
                        Type = ReportPhotoTypeEnum.Evidence
                    })
                    .ToList()
            };

            reportRequestSent = true;
            var report = await reports.CreateAsync(createRequest, cancellationToken);

            return report is null
                ? ReportSubmissionResult.Fail(
                    "El reporte se envió, pero la API no devolvió el folio. Revisa la lista de reportes.",
                    reportMayHaveBeenCreated: true)
                : ReportSubmissionResult.Ok(report);
        }
        catch (OperationCanceledException)
        {
            if (!reportRequestSent)
            {
                await CleanupAsync(uploaded);
            }

            throw;
        }
        catch (ApiRequestException exception)
        {
            await CleanupAsync(uploaded);

            return ReportSubmissionResult.Fail(exception.Message, exception.Errors);
        }
        catch (HttpRequestException)
        {
            if (!reportRequestSent)
            {
                await CleanupAsync(uploaded);
            }

            return ReportSubmissionResult.Fail(
                "No se pudo conectar con el servidor. Revisa tu conexión e inténtalo de nuevo.",
                reportMayHaveBeenCreated: reportRequestSent);
        }
        catch (Exception exception)
        {
            if (!reportRequestSent)
            {
                await CleanupAsync(uploaded);
            }

            return ReportSubmissionResult.Fail(
                $"No se pudo registrar el reporte: {exception.Message}",
                reportMayHaveBeenCreated: reportRequestSent);
        }
    }

    private async Task CleanupAsync(IReadOnlyList<MediaFileModel> uploaded)
    {
        foreach (var mediaFile in uploaded)
        {
            await media.TryDeleteAsync(mediaFile.RelativePath, CancellationToken.None);
        }
    }
}
