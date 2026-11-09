using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Card
{
    /// <summary>Contenido de la cabecera.</summary>
    [Parameter]
    public RenderFragment? Header { get; set; }

    /// <summary>Contenido del pie.</summary>
    [Parameter]
    public RenderFragment? Footer { get; set; }

    /// <summary>Contenido principal.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Quita el padding de la tarjeta. Util cuando el contenido ya trae el
    /// suyo, por ejemplo una galeria de imagenes a sangre.
    /// </summary>
    [Parameter]
    public bool Flush { get; set; }

    private string CssClass => Flush ? "ui-card ui-card--flush" : "ui-card";
}
