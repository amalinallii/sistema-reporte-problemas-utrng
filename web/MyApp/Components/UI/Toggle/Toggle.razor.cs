using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Toggle
{
    /// <summary>Estado del interruptor.</summary>
    [Parameter]
    public bool Checked { get; set; }

    /// <summary>Notifica el cambio de estado. Usar con <c>@bind-Checked</c>.</summary>
    [Parameter]
    public EventCallback<bool> CheckedChanged { get; set; }

    /// <summary>Texto visible al lado de la pista.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Deshabilita el interruptor.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    private async Task OnChanged(ChangeEventArgs e)
    {
        Checked = e.Value is true;
        await CheckedChanged.InvokeAsync(Checked);
    }
}
