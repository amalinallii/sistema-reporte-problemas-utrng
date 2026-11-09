using Microsoft.AspNetCore.Components;
using MyApp.Components.UI;
using MyApp.Models;

namespace MyApp.Pages.Reportar;

/// <summary>Paso 1 del reporte: edificio, tipo de area y ubicacion exacta.</summary>
public partial class ReportLocationSection
{
    [Parameter]
    public IReadOnlyList<SelectOption> LocationOptions { get; set; } = [];

    [Parameter]
    public string? SelectedLocation { get; set; }

    [Parameter]
    public EventCallback<string?> SelectedLocationChanged { get; set; }

    [Parameter]
    public LocationModel? SelectedLocationModel { get; set; }

    [Parameter]
    public string? LocationError { get; set; }

    [Parameter]
    public bool Loading { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public GeoPosition? Position { get; set; }

    [Parameter]
    public EventCallback<GeoPosition?> PositionChanged { get; set; }
}
