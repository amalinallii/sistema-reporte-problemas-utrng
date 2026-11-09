using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Toast
{
    /// <summary>Variante visual. Ademas elige el rol ARIA por defecto.</summary>
    [Parameter]
    public ToastVariant Variant { get; set; } = ToastVariant.Info;

    /// <summary>Titulo del aviso.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Cuerpo del aviso.</summary>
    [Parameter]
    public string? Message { get; set; }

    /// <summary>Icono opcional. El significado lo carga el texto, el icono solo refuerza.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 18;

    /// <summary>Muestra el boton de cerrar.</summary>
    [Parameter]
    public bool ShowClose { get; set; } = true;

    /// <summary>Se dispara al pulsar el boton de cerrar.</summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    /// <summary>Contenido adicional, por ejemplo una accion.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Rol ARIA. Por defecto, alert para lo grave y status para el resto.</summary>
    [Parameter]
    public string? Role { get; set; }

    /// <summary>Texto accesible del boton de cerrar.</summary>
    [Parameter]
    public string CloseLabel { get; set; } = "Cerrar";

    private string CssClass => $"ui-toast ui-toast--{Variant.ToString().ToLowerInvariant()}";

    private string DefaultRole =>
        Role ?? (Variant is ToastVariant.Warning or ToastVariant.Danger ? "alert" : "status");
}
