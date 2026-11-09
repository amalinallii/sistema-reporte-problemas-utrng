using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class PhotoPicker
{
    private readonly string cameraInputId = $"ui-photo-camera-{Guid.NewGuid():N}";
    private readonly string fileInputId = $"ui-photo-files-{Guid.NewGuid():N}";
    private readonly string hintId = $"ui-photo-hint-{Guid.NewGuid():N}";
    private readonly string errorsId = $"ui-photo-errors-{Guid.NewGuid():N}";

    private int cameraInputKey;
    private int fileInputKey;
    private bool isReading;
    private bool disposed;
    private IReadOnlyList<string> errors = [];

    /// <summary>Fotos actuales. El componente no las modifica en sitio.</summary>
    [Parameter]
    public IReadOnlyList<PhotoAttachment> Photos { get; set; } = [];

    /// <summary>Se dispara con una lista nueva cada vez que se agrega o quita una foto.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<PhotoAttachment>> PhotosChanged { get; set; }

    /// <summary>False reemplaza la foto; true acumula hasta <see cref="MaxFiles"/>.</summary>
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>Maximo de fotos cuando <see cref="Multiple"/> es true.</summary>
    [Parameter]
    public int MaxFiles { get; set; } = 5;

    /// <summary>Peso maximo de cada archivo, en bytes.</summary>
    [Parameter]
    public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024;

    /// <summary>Peso maximo del conjunto, en bytes. Protege la memoria del navegador.</summary>
    [Parameter]
    public long MaxTotalBytes { get; set; } = 30 * 1024 * 1024;

    /// <summary>Tipos aceptados por el selector nativo.</summary>
    [Parameter]
    public string Accept { get; set; } = "image/*";

    /// <summary>Tipos MIME que el componente acepta al leer los archivos.</summary>
    [Parameter]
    public IReadOnlyCollection<string> AllowedContentTypes { get; set; } =
        ["image/jpeg", "image/jpg", "image/png", "image/webp"];

    /// <summary>Bloquea las acciones de agregar y eliminar.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Etiqueta opcional sobre las acciones.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Texto de ayuda. Si se omite se explica el limite automaticamente.</summary>
    [Parameter]
    public string? Hint { get; set; }

    /// <summary>Texto accesible del boton de eliminar.</summary>
    [Parameter]
    public string RemoveLabel { get; set; } = "Eliminar foto";

    private int EffectiveMaxFiles => Multiple ? Math.Max(1, MaxFiles) : 1;

    private bool CanAdd => !Multiple || Photos.Count < EffectiveMaxFiles;

    private bool IsBusy => Disabled || isReading;

    private string GroupLabel => string.IsNullOrWhiteSpace(Label) ? "Fotos" : Label;

    private string DescribedBy => errors.Count > 0
        ? $"{hintId} {errorsId}"
        : hintId;

    private string HintText => string.IsNullOrWhiteSpace(Hint)
        ? $"JPG, PNG o WEBP · {(Multiple ? $"hasta {EffectiveMaxFiles} fotos · " : string.Empty)}máx. {PhotoAttachment.FormatSize(MaxFileSizeBytes)} por archivo"
        : Hint;

    private async Task OnCameraSelectedAsync(InputFileChangeEventArgs e)
        => await AddFilesAsync([e.File]);

    private async Task OnFilesSelectedAsync(InputFileChangeEventArgs e)
    {
        IReadOnlyList<IBrowserFile> files;

        try
        {
            files = Multiple ? e.GetMultipleFiles(EffectiveMaxFiles) : [e.File];
        }
        catch (InvalidOperationException)
        {
            errors = [$"Selecciona como máximo {EffectiveMaxFiles} {(EffectiveMaxFiles == 1 ? "foto" : "fotos")}."];
            fileInputKey++;

            if (!disposed)
            {
                StateHasChanged();
            }

            return;
        }
        catch (Exception exception)
        {
            errors = [$"No se pudieron leer los archivos: {exception.Message}"];
            fileInputKey++;

            if (!disposed)
            {
                StateHasChanged();
            }

            return;
        }

        await AddFilesAsync(files);
    }

    private async Task AddFilesAsync(IReadOnlyList<IBrowserFile> files)
    {
        if (Disabled || isReading || disposed || files.Count == 0)
        {
            return;
        }

        isReading = true;

        var problems = new List<string>();
        var accepted = new List<PhotoAttachment>();
        var slots = Multiple ? EffectiveMaxFiles - Photos.Count : 1;
        var totalBytes = Multiple ? Photos.Sum(photo => photo.Size) : 0;

        try
        {
            foreach (var file in files)
            {
                if (accepted.Count >= slots)
                {
                    problems.Add($"Solo se permiten {EffectiveMaxFiles} {(EffectiveMaxFiles == 1 ? "foto" : "fotos")}.");
                    break;
                }

                if (file.Size > MaxFileSizeBytes)
                {
                    problems.Add($"«{file.Name}» supera el límite de {PhotoAttachment.FormatSize(MaxFileSizeBytes)}.");
                    continue;
                }

                if (!AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
                {
                    problems.Add($"«{file.Name}» no es una imagen compatible.");
                    continue;
                }

                if (totalBytes + file.Size > MaxTotalBytes)
                {
                    problems.Add($"«{file.Name}» excede el espacio total permitido ({PhotoAttachment.FormatSize(MaxTotalBytes)}).");
                    continue;
                }

                accepted.Add(await ReadFileAsync(file));
                totalBytes += file.Size;
            }

            if (accepted.Count > 0)
            {
                IReadOnlyList<PhotoAttachment> updated = Multiple
                    ? [.. Photos, .. accepted]
                    : [accepted[^1]];

                await PhotosChanged.InvokeAsync(updated);
            }
        }
        catch (Exception exception)
        {
            problems.Add($"No se pudieron procesar las fotos: {exception.Message}");
        }
        finally
        {
            isReading = false;
            errors = problems;
            cameraInputKey++;
            fileInputKey++;

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    private async Task<PhotoAttachment> ReadFileAsync(IBrowserFile file)
    {
        await using var stream = file.OpenReadStream(MaxFileSizeBytes);
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);

        var dataUrl = $"data:{file.ContentType};base64,{Convert.ToBase64String(memory.ToArray())}";

        return new PhotoAttachment(Guid.NewGuid(), file.Name, file.ContentType, file.Size, dataUrl);
    }

    private async Task RemoveAsync(PhotoAttachment photo)
    {
        if (Disabled || isReading || disposed)
        {
            return;
        }

        errors = [];
        var updated = Photos.Where(item => item.Id != photo.Id).ToList();

        await PhotosChanged.InvokeAsync(updated);
    }

    public void Dispose() => disposed = true;
}
