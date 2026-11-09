using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

/// <summary>
/// Envoltorio del mapa de Google: inicializa el mapa, sincroniza los
/// marcadores de ubicaciones y el punto seleccionado, y libera el contenedor.
/// </summary>
public partial class MapCanvas : IAsyncDisposable
{
    [Inject]
    private GoogleMapsService Maps { get; set; } = default!;

    private readonly string containerId = $"ui-map-canvas-{Guid.NewGuid():N}";

    private DotNetObjectReference<MapCanvas>? selfReference;
    private IReadOnlyList<MapMarker>? syncedMarkers;
    private GeoPosition? syncedPoint;
    private bool initialized;
    private bool failed;
    private bool disposed;
    private string? errorMessage;

    /// <summary>Latitud del centro cuando no hay un punto seleccionado.</summary>
    [Parameter]
    public double CenterLatitude { get; set; } = 19.4326;

    /// <summary>Longitud del centro cuando no hay un punto seleccionado.</summary>
    [Parameter]
    public double CenterLongitude { get; set; } = -99.1332;

    /// <summary>Zoom inicial.</summary>
    [Parameter]
    public int Zoom { get; set; } = 14;

    /// <summary>Alto del contenedor, como valor CSS (por ejemplo, 480px o 100%).</summary>
    [Parameter]
    public string Height { get; set; } = "480px";

    /// <summary>Cuando es true, los clics del mapa se notifican por <see cref="PointSelected"/>.</summary>
    [Parameter]
    public bool Interactive { get; set; }

    /// <summary>Marcadores de las ubicaciones guardadas.</summary>
    [Parameter]
    public IReadOnlyList<MapMarker> Markers { get; set; } = [];

    /// <summary>Punto seleccionado. Se dibuja como un marcador independiente.</summary>
    [Parameter]
    public GeoPosition? SelectedPoint { get; set; }

    /// <summary>Titulo del marcador del punto seleccionado.</summary>
    [Parameter]
    public string MarkerTitle { get; set; } = "Punto seleccionado";

    /// <summary>Centra el mapa en el punto cuando cambia.</summary>
    [Parameter]
    public bool PanOnPointSelected { get; set; } = true;

    /// <summary>Se dispara al hacer clic sobre el mapa.</summary>
    [Parameter]
    public EventCallback<GeoPosition> PointSelected { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (disposed || failed)
        {
            return;
        }

        if (!initialized)
        {
            await InitializeAsync();
            return;
        }

        await SyncMarkersAsync();
        await SyncSelectedPointAsync();
    }

    [JSInvokable]
    public Task OnMapClicked(double latitude, double longitude)
        => PointSelected.InvokeAsync(new GeoPosition(latitude, longitude, null));

    private async Task InitializeAsync()
    {
        try
        {
            GeoPosition center = SelectedPoint
                ?? new GeoPosition(CenterLatitude, CenterLongitude, null);

            await Maps.InitAsync(containerId, center.Latitude, center.Longitude, Zoom);

            if (Interactive)
            {
                selfReference ??= DotNetObjectReference.Create(this);
                await Maps.EnableClickAsync(containerId, selfReference);
            }

            initialized = true;

            await SyncMarkersAsync(force: true);
            await SyncSelectedPointAsync(force: true);
        }
        catch (Exception exception)
        {
            failed = true;
            errorMessage = $"No se pudo cargar el mapa: {exception.Message}";

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    private async Task SyncMarkersAsync(bool force = false)
    {
        if (!force && ReferenceEquals(syncedMarkers, Markers))
        {
            return;
        }

        try
        {
            await Maps.SetLocationMarkersAsync(containerId, Markers);
            syncedMarkers = Markers;
        }
        catch (Exception exception)
        {
            errorMessage = $"No se pudieron dibujar las ubicaciones: {exception.Message}";

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    private async Task SyncSelectedPointAsync(bool force = false)
    {
        if (SelectedPoint is null || (!force && syncedPoint == SelectedPoint))
        {
            return;
        }

        try
        {
            if (PanOnPointSelected)
            {
                await Maps.PanToAsync(
                    containerId,
                    SelectedPoint.Latitude,
                    SelectedPoint.Longitude);
            }

            await Maps.AddMarkerAsync(
                containerId,
                SelectedPoint.Latitude,
                SelectedPoint.Longitude,
                MarkerTitle);

            syncedPoint = SelectedPoint;
        }
        catch (Exception exception)
        {
            errorMessage = $"No se pudo marcar el punto: {exception.Message}";

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        disposed = true;

        selfReference?.Dispose();
        selfReference = null;

        if (initialized)
        {
            initialized = false;
            await Maps.DisposeMapAsync(containerId);
        }
    }
}
