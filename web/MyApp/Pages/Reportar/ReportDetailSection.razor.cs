using Microsoft.AspNetCore.Components;
using MyApp.Components.UI;

namespace MyApp.Pages.Reportar;

/// <summary>Paso 2 del reporte: categoria del problema y descripcion.</summary>
public partial class ReportDetailSection
{
    [Parameter]
    public IEnumerable<SelectOptionGroup> ProblemTypeGroups { get; set; } = [];

    [Parameter]
    public string? ProblemTypeValue { get; set; }

    [Parameter]
    public EventCallback<string?> ProblemTypeChanged { get; set; }

    [Parameter]
    public string? ProblemError { get; set; }

    [Parameter]
    public string Description { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> DescriptionChanged { get; set; }

    [Parameter]
    public EventCallback DescriptionBlur { get; set; }

    [Parameter]
    public string? DescriptionError { get; set; }

    [Parameter]
    public bool Disabled { get; set; }
}
