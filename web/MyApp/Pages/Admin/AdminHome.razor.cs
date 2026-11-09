using Microsoft.AspNetCore.Components;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages.Admin;

public partial class AdminHome
{
    private const string MapContainerId = "admin-locations-map";
    private const int MapZoom = 14;
    private const double DefaultLatitude = 19.4326;
    private const double DefaultLongitude = -99.1332;

    [Inject] private LocationApiService Locations { get; set; } = default!;
    [Inject] private ProblemTypeApiService ProblemTypes { get; set; } = default!;
    [Inject] private SpecialtyApiService Specialties { get; set; } = default!;
    [Inject] private ReportPhotoApiService ReportPhotos { get; set; } = default!;
    [Inject] private ReportApiService Reports { get; set; } = default!;
    [Inject] private GoogleMapsService Maps { get; set; } = default!;

    private IReadOnlyList<LocationModel> locations = [];
    private IReadOnlyList<ProblemTypeModel> problemTypes = [];
    private IReadOnlyList<SpecialtyModel> specialties = [];
    private IReadOnlyList<ReportPhotoModel> reportPhotos = [];
    private IReadOnlyList<ReportModel> reports = [];

    private bool isLoading = true;
    private bool mapInitialized;
    private bool mapFailed;
    private string? loadError;
    private string? mapError;
    private double mapLatitude = DefaultLatitude;
    private double mapLongitude = DefaultLongitude;

    private IReadOnlyList<LocationModel> locationsWithCoordinates =>
        locations
            .Where(location => location.Latitude.HasValue && location.Longitude.HasValue)
            .ToList();

    private readonly IReadOnlyList<DataTableColumn> problemTypeColumns =
    [
        new() { Header = "Nombre" },
        new() { Header = "Especialidad" },
        new() { Header = "Prioridad", AlignEnd = true },
    ];

    private readonly IReadOnlyList<DataTableColumn> specialtyColumns =
    [
        new() { Header = "Nombre" },
        new() { Header = "Descripción" },
        new() { Header = "Activa" },
    ];

    private readonly IReadOnlyList<DataTableColumn> reportPhotoColumns =
    [
        new() { Header = "URL" },
        new() { Header = "Tipo" },
        new() { Header = "Subida" },
    ];

    private readonly IReadOnlyList<DataTableColumn> reportColumns =
    [
        new() { Header = "Folio" },
        new() { Header = "Tipo" },
        new() { Header = "Especialidad" },
        new() { Header = "Estado" },
        new() { Header = "Prioridad" },
        new() { Header = "Creado" },
    ];

    protected override async Task OnInitializedAsync()
    {
        try
        {
            locations = await Locations.GetAllAsync();
            problemTypes = await ProblemTypes.GetAllAsync();
            specialties = await Specialties.GetAllAsync();
            reportPhotos = await ReportPhotos.GetAllAsync();
            reports = await Reports.GetAllAsync();
        }
        catch (ApiRequestException exception)
        {
            loadError = $"No se pudieron cargar los datos: {exception.Message}";
        }
        catch (HttpRequestException)
        {
            loadError = "No se pudieron cargar los datos: no se pudo conectar con el servidor.";
        }
        catch (Exception exception)
        {
            loadError = $"No se pudieron cargar los datos: {exception.Message}";
        }
        finally
        {
            isLoading = false;
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (isLoading || mapInitialized || mapFailed)
        {
            return;
        }

        try
        {
            IReadOnlyList<LocationModel> located = locationsWithCoordinates;

            if (located.Count > 0)
            {
                mapLatitude = located.Average(location => (double)location.Latitude!.Value);
                mapLongitude = located.Average(location => (double)location.Longitude!.Value);
            }

            await Maps.InitAsync(MapContainerId, mapLatitude, mapLongitude, MapZoom);
            await Maps.SetLocationMarkersAsync(MapContainerId, BuildMarkers(located));
            mapInitialized = true;
        }
        catch (Exception exception)
        {
            mapFailed = true;
            mapError = $"No se pudo cargar el mapa: {exception.Message}";
            StateHasChanged();
        }
    }

    private static IReadOnlyList<MapMarker> BuildMarkers(IEnumerable<LocationModel> locations)
        => locations
            .Select(location => new MapMarker(
                (double)location.Latitude!.Value,
                (double)location.Longitude!.Value,
                BuildMarkerTitle(location)))
            .ToList();

    private static string BuildMarkerTitle(LocationModel location)
        => string.IsNullOrWhiteSpace(location.Description)
            ? location.AreaType.ToString()
            : $"{location.AreaType} — {location.Description}";

    private static string StatusText(ReportStatus status) => status switch
    {
        ReportStatus.Pendiente => "Pendiente",
        ReportStatus.Asignado => "Asignado",
        ReportStatus.EnProceso => "En proceso",
        ReportStatus.Resuelto => "Resuelto",
        ReportStatus.Cerrado => "Cerrado",
        ReportStatus.Cancelado => "Cancelado",
        _ => "Sin estado"
    };

    private static BadgeVariant StatusVariant(ReportStatus status) => status switch
    {
        ReportStatus.Resuelto or ReportStatus.Cerrado => BadgeVariant.Success,
        ReportStatus.Cancelado => BadgeVariant.Danger,
        ReportStatus.Asignado or ReportStatus.EnProceso => BadgeVariant.Info,
        _ => BadgeVariant.Warning
    };

    private static string PriorityText(ReportPriority priority) => priority switch
    {
        ReportPriority.Normal => "Normal",
        ReportPriority.Medium => "Media",
        ReportPriority.Urgent => "Urgente",
        _ => "Sin prioridad"
    };

    private static BadgeVariant PriorityVariant(ReportPriority priority) => priority switch
    {
        ReportPriority.Urgent => BadgeVariant.Danger,
        ReportPriority.Medium => BadgeVariant.Warning,
        _ => BadgeVariant.Info
    };

    public async ValueTask DisposeAsync()
    {
        if (mapInitialized)
        {
            await Maps.DisposeMapAsync(MapContainerId);
        }
    }
}
