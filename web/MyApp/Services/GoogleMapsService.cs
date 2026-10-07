using Microsoft.JSInterop;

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
