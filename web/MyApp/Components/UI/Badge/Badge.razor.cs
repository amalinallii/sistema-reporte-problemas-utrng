using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Badge
{
    /// <summary>Variante visual.</summary>
    [Parameter]
    public BadgeVariant Variant { get; set; } = BadgeVariant.Info;

    /// <summary>Icono opcional antes del texto.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 12;

    /// <summary>Texto del chip.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private string CssClass => $"ui-badge ui-badge--{Variant.ToString().ToLowerInvariant()}";
}
