using Microsoft.AspNetCore.Components;

namespace MyApp.Pages.Reportar;

/// <summary>Accion final del reporte: enviar y mostrar el avance del envio.</summary>
public partial class ReportSubmitBar
{
    [Parameter]
    public bool Saving { get; set; }

    [Parameter]
    public string? SavingMessage { get; set; }

    [Parameter]
    public string? FormError { get; set; }

    [Parameter]
    public EventCallback OnSubmit { get; set; }
}
