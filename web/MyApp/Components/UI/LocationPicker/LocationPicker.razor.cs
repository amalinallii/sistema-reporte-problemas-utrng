using System.Globalization;
using Microsoft.AspNetCore.Components;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

/// <summary>
/// Boton para leer la ubicacion del navegador y mapa de confirmacion. El
/// dibujo del mapa se delega en <see cref="MapCanvas"/>.
/// </summary>
public partial class LocationPicker : IDisposable
{
    [Inject]
    private GeolocationService Geolocation { get; set; } = default!;

    [Inject]
    private ValidationService Validation { get; set; } = default!;

    /// <summary>Posicion seleccionada. Es un componente controlado: se enlaza con @bind-Position.</summary>
    [Parameter]
    public GeoPosition? Position { get; set; }

    [Parameter]
    public EventCallback<GeoPosition?> PositionChanged { get; set; }

    /// <summary>Bloquea el boton mientras el formulario esta enviandose.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Texto del boton.</summary>
    [Parameter]
    public string ButtonText { get; set; } = "Usar mi ubicación exacta";

    /// <summary>Texto del boton mientras se lee la ubicacion.</summary>
    [Parameter]
    public string LocatingText { get; set; } = "Obteniendo ubicación...";

    /// <summary>Titulo del marcador del mapa.</summary>
    [Parameter]
    public string MarkerTitle { get; set; } = "Ubicación exacta";

    /// <summary>Zoom inicial del mapa.</summary>
    [Parameter]
    public int Zoom { get; set; } = 16;

    /// <summary>Texto de ayuda bajo el mapa.</summary>
    [Parameter]
    public string? Hint { get; set; }

    private string? locationError;
    private bool isLocating;
    private bool disposed;

    private string CoordinatesText => Position is null
        ? string.Empty
        : string.Create(
            CultureInfo.InvariantCulture,
            $"{Position.Latitude:0.######}, {Position.Longitude:0.######}");

    private async Task UseMyLocationAsync()
    {
        if (Disabled || isLocating || disposed)
        {
            return;
        }

        isLocating = true;
        locationError = null;

        StateHasChanged();

        try
        {
            var result = await Geolocation.ReadAsync();

            if (disposed)
            {
                return;
            }

            if (result is null)
            {
                locationError = Geolocation.LastError ?? "No se pudo obtener tu ubicación.";
                return;
            }

            var coordinateError = await Validation.ValidateCoordinatesAsync(
                result.Latitude,
                result.Longitude);

            if (coordinateError is not null)
            {
                locationError = coordinateError;
                return;
            }

            await PositionChanged.InvokeAsync(result);
        }
        catch (Exception exception)
        {
            locationError = $"No se pudo leer tu ubicación: {exception.Message}";
        }
        finally
        {
            isLocating = false;

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    public void Dispose()
    {
        disposed = true;
    }
}
