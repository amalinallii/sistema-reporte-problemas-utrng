using Microsoft.AspNetCore.Components;
using MyApp.Helpers;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages.Mapa;

public partial class Mapa
{
    [Inject]
    private LocationApiService Locations { get; set; } = default!;

    private readonly List<LocationModel> locations = [];

    private IReadOnlyList<MapMarker> markers = [];
    private GeoPosition? pendingPoint;
    private string? errorMessage;

    protected override async Task OnInitializedAsync()
    {
        await LoadLocationsAsync();
    }

    private async Task LoadLocationsAsync()
    {
        try
        {
            var result = await Locations.GetAllAsync();

            locations.Clear();
            locations.AddRange(result);

            RefreshMarkers();
        }
        catch (ApiRequestException exception)
        {
            errorMessage = $"No se pudieron cargar las ubicaciones: {exception.Message}";
        }
        catch (HttpRequestException)
        {
            errorMessage = "No se pudieron cargar las ubicaciones: no se pudo conectar con el servidor.";
        }
        catch (Exception exception)
        {
            errorMessage = $"No se pudieron cargar las ubicaciones: {exception.Message}";
        }
    }

    private void OnMapClicked(GeoPosition position)
    {
        pendingPoint = position;
    }

    private void OnLocationCreated(LocationModel created)
    {
        locations.Insert(0, created);

        RefreshMarkers();
    }

    private void RefreshMarkers()
    {
        markers = locations
            .Where(location => location.Latitude is not null && location.Longitude is not null)
            .Select(location => new MapMarker(
                (double)location.Latitude!.Value,
                (double)location.Longitude!.Value,
                LocationFormatting.MarkerTitle(location)))
            .ToList();
    }
}
