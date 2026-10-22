using Microsoft.JSInterop;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Envoltura de <c>wwwroot/js/google-maps.js</c>. Ningún mapa usa la API sin pasar por aquí.
/// </summary>
public sealed class GoogleMapsService : IAsyncDisposable
{
    private const string ModulePath = "./js/google-maps.js";

    private readonly IJSRuntime jsRuntime;
    private readonly MapsOptions options;

    private IJSObjectReference? module;

    public GoogleMapsService(IJSRuntime jsRuntime, MapsOptions options)
    {
        this.jsRuntime = jsRuntime;
        this.options = options;
    }

    public async Task InitAsync(string containerId, double latitude, double longitude, int zoom)
    {
        var maps = await EnsureModuleAsync();

        await maps.InvokeVoidAsync(
            "initMap",
            containerId,
            options.ApiKey,
            latitude,
            longitude,
            zoom);
    }

    public async Task PanToAsync(string containerId, double latitude, double longitude)
    {
        var maps = await EnsureModuleAsync();

        await maps.InvokeVoidAsync("panTo", containerId, latitude, longitude);
    }

    /// <summary>Coloca o mueve el marcador de la ubicación seleccionada.</summary>
    public async Task AddMarkerAsync(string containerId, double latitude, double longitude, string? title = null)
    {
        var maps = await EnsureModuleAsync();

        await maps.InvokeVoidAsync("addMarker", containerId, latitude, longitude, title);
    }

    /// <summary>Reemplaza los marcadores de las ubicaciones guardadas.</summary>
    public async Task SetLocationMarkersAsync(string containerId, IReadOnlyList<MapMarker> markers)
    {
        var maps = await EnsureModuleAsync();

        await maps.InvokeVoidAsync("setLocationMarkers", containerId, markers);
    }

    /// <summary>
    /// Escucha los clics sobre el mapa. <typeparamref name="T"/> debe exponer un
    /// método <c>[JSInvokable] OnMapClicked(double, double)</c>.
    /// </summary>
    public async Task EnableClickAsync<T>(string containerId, DotNetObjectReference<T> reference)
        where T : class
    {
        var maps = await EnsureModuleAsync();

        await maps.InvokeVoidAsync("onMapClick", containerId, reference);
    }

    /// <summary>
    /// Libera el mapa del contenedor. Puede fallar si el circuito se cortó durante la navegación.
    /// </summary>
    public async Task DisposeMapAsync(string containerId)
    {
        try
        {
            var maps = await EnsureModuleAsync();

            await maps.InvokeVoidAsync("disposeMap", containerId);
        }
        catch (JSDisconnectedException)
        {
            // El circuito ya no existe; el mapa muere con la página de todos modos.
        }
    }

    private async Task<IJSObjectReference> EnsureModuleAsync()
        => module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

    public async ValueTask DisposeAsync()
    {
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
