using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class ActionBar
{
    /// <summary>Accion principal. Ocupa el espacio que sobra.</summary>
    [Parameter]
    public RenderFragment? Primary { get; set; }

    /// <summary>Acciones secundarias. A la derecha, con ancho propio.</summary>
    [Parameter]
    public RenderFragment? Secondary { get; set; }

    /// <summary>Contenido adicional, entre la principal y las secundarias.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
