using Microsoft.AspNetCore.Components;
using MyApp.Models;

namespace MyApp.Pages.Reportar;

/// <summary>Paso 3 del reporte: evidencia fotografica.</summary>
public partial class ReportEvidenceSection
{
    [Parameter]
    public IReadOnlyList<PhotoAttachment> Photos { get; set; } = [];

    [Parameter]
    public EventCallback<IReadOnlyList<PhotoAttachment>> PhotosChanged { get; set; }

    [Parameter]
    public string? PhotoError { get; set; }

    [Parameter]
    public bool Disabled { get; set; }
}
