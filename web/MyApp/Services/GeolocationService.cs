using Microsoft.JSInterop;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Lectura de la posición del navegador mediante geolocation.js.
/// </summary>
/// <remarks>
/// La primera lectura queda en memoria y no se vuelve a pedir el permiso. Si hace
/// falta forzar una lectura nueva hay que llamar a <see cref="ReadAsync"/>.
/// </remarks>
public sealed class GeolocationService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private IJSObjectReference? module;
    private DotNetObjectReference<GeolocationService>? selfReference;
    private GeoPosition? cached;
    private Task<GeoPosition?>? inFlight;

    /// <summary>Motivo por el que falló la última lectura, o null si funcionó.</summary>
    public string? LastError { get; private set; }

    /// <summary>Posición ya leída en esta sesión, o null si no se ha conseguido.</summary>
    public GeoPosition? Current => cached;

    /// <summary>True si la posición se leyó de verdad, sin recurrir a un valor por defecto.</summary>
    public bool HasRead => cached is not null;

    /// <summary>
    /// Devuelve la posición ya leída sin volver a preguntar al navegador.
    /// La primera llamada sí lee; si hay una lectura en curso, la espera.
    /// </summary>
    public Task<GeoPosition?> EnsureAsync()
        => cached is not null ? Task.FromResult<GeoPosition?>(cached) : ReadAsync();

    /// <summary>Fuerza una lectura nueva. Dos llamadas seguidas comparten la misma.</summary>
    public Task<GeoPosition?> ReadAsync() => inFlight ??= ReadCoreAsync();

    private async Task<GeoPosition?> ReadCoreAsync()
    {
        LastError = null;

        try
        {
            module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/geolocation.js");
            selfReference ??= DotNetObjectReference.Create(this);

            var error = await module.InvokeAsync<string?>("getCurrentPositionOnce", selfReference);

            if (!string.IsNullOrWhiteSpace(error))
            {
                LastError = error;
            }
        }
        catch (Exception exception)
        {
            LastError = $"No se pudo leer la ubicación: {exception.Message}";
        }
        finally
        {
            inFlight = null;
        }

        return cached;
    }

    /// <summary>
    /// Recibe la posición desde geolocation.js a través de DotNet. Ignora valores
    /// no finitos, que llegan como NaN cuando el navegador no sabe la posición.
    /// </summary>
    [JSInvokable]
    public void SetPosition(double latitude, double longitude, double accuracy)
    {
        if (!double.IsFinite(latitude) || !double.IsFinite(longitude))
        {
            return;
        }

        cached = new GeoPosition(latitude, longitude, double.IsFinite(accuracy) ? accuracy : null);
    }

    public async ValueTask DisposeAsync()
    {
        selfReference?.Dispose();
        selfReference = null;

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
