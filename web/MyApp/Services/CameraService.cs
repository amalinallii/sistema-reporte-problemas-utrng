using Microsoft.JSInterop;

namespace MyApp.Services;

/// <summary>
/// Acceso a la cámara del navegador mediante camera.js.
/// </summary>
/// <remarks>
/// Detener las pistas es lo único que apaga el indicador de cámara del navegador,
/// por eso hay que llamar a <see cref="StopAsync"/> y no solo dejar de usar el vídeo.
/// </remarks>
public sealed class CameraService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private IJSObjectReference? module;
    private Task<string?>? inFlight;

    public bool IsRunning { get; private set; }

    /// <summary>Motivo por el que falló el último arranque, o null si funcionó.</summary>
    public string? LastError { get; private set; }

    /// <summary>Imagen del último frame en PNG base64, o null si no hay vídeo listo.</summary>
    public string? LastFrame { get; private set; }

    /// <summary>
    /// Abre la cámara y la engancha al vídeo indicado. Devuelve null si arrancó
    /// bien; en caso contrario devuelve el motivo y <see cref="LastError"/> queda puesto.
    /// </summary>
    public Task<string?> StartAsync(string videoId)
        => inFlight ??= StartCoreAsync(videoId);

    private async Task<string?> StartCoreAsync(string videoId)
    {
        LastError = null;
        LastFrame = null;

        try
        {
            module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/camera.js");

            var error = await module.InvokeAsync<string?>("startCamera", videoId);

            if (!string.IsNullOrWhiteSpace(error))
            {
                LastError = error;
                IsRunning = false;
            }
            else
            {
                IsRunning = true;
            }

            return error;
        }
        catch (Exception exception)
        {
            LastError = $"No se pudo abrir la cámara: {exception.Message}";
            IsRunning = false;
            return LastError;
        }
        finally
        {
            inFlight = null;
        }
    }

    /// <summary>Captura el frame actual como PNG en base64, o null si el vídeo no está listo.</summary>
    public async Task<string?> CaptureAsync(string videoId)
    {
        if (module is null)
        {
            return null;
        }

        return await module.InvokeAsync<string?>("captureFrame", videoId);
    }

    /// <summary>Detiene las pistas de la cámara.</summary>
    public async Task StopAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeAsync<object?>("stopCamera");
        }
        catch (JSDisconnectedException)
        {
            // El circuito ya no existe; la cámara se cierra con la pestaña.
        }

        IsRunning = false;
        LastFrame = null;
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await StopAsync();
        }
        catch (Exception)
        {
            // La aplicación se está cerrando: no importa limpiar.
        }

        if (module is null)
        {
            return;
        }

        try
        {
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // La aplicación se está cerrando: no importa limpiar.
        }

        module = null;
    }
}
