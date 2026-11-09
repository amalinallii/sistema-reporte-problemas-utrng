using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Pill
{
    /// <summary>Texto del chip.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Estado activo. Cambia el aspecto y lo anuncia a lectores de pantalla.</summary>
    [Parameter]
    public bool Active { get; set; }

    /// <summary>Deshabilita el chip.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Se dispara al pulsarlo.</summary>
    [Parameter]
    public EventCallback OnClick { get; set; }

    /// <summary>Icono opcional antes del texto.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 14;

    private string CssClass => Active ? "ui-pill ui-pill--active" : "ui-pill";

    private string AriaPressed => Active ? "true" : "false";
}
