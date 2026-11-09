using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Timeline
{
    /// <summary>Pasos a mostrar, en orden.</summary>
    [Parameter]
    public IReadOnlyList<TimelineItem> Items { get; set; } = [];

    private static string StateLabel(TimelineState state) => state switch
    {
        TimelineState.Completed => "Completado",
        TimelineState.Current => "En curso",
        _ => "Pendiente",
    };
}
