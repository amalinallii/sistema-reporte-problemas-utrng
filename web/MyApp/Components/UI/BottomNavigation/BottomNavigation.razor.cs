using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class BottomNavigation
{
    /// <summary>Elementos de la barra. La guia esta pensada para hasta cinco.</summary>
    [Parameter]
    public IReadOnlyList<BottomNavigationItem> Items { get; set; } = [];

    /// <summary>Ruta del elemento activo. Compara con el <c>Href</c> de cada item.</summary>
    [Parameter]
    public string? ActiveHref { get; set; }

    /// <summary>Indice del elemento activo, si se prefiere por posicion.</summary>
    [Parameter]
    public int? ActiveIndex { get; set; }

    /// <summary>Indice del elemento que se destaca con el boton central.</summary>
    [Parameter]
    public int? HighlightIndex { get; set; }

    /// <summary>Nombre accesible de la barra.</summary>
    [Parameter]
    public string AriaLabel { get; set; } = "Navegacion principal";

    /// <summary>Se dispara al pulsar un elemento.</summary>
    [Parameter]
    public EventCallback<BottomNavigationItem> OnNavigate { get; set; }

    private static string LinkCssClass(BottomNavigationItem item, bool isHighlighted) =>
        isHighlighted ? "ui-bottom-nav__link ui-bottom-nav__link--highlight" : "ui-bottom-nav__link";

    private static RenderFragment Glyph(BottomNavigationItem item, bool isHighlighted) => builder =>
    {
        if (isHighlighted)
        {
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", "ui-bottom-nav__highlight");
            builder.OpenComponent<Icon>(2);
            builder.AddAttribute(3, "Name", item.Icon);
            builder.AddAttribute(4, "Size", 28);
            builder.CloseComponent();
            builder.CloseElement();
            return;
        }

        builder.OpenComponent<Icon>(0);
        builder.AddAttribute(1, "Name", item.Icon);
        builder.AddAttribute(2, "Size", 22);
        builder.CloseComponent();
    };

    private static string? AriaCurrent(bool isActive) => isActive ? "page" : null;

    private bool IsActive(int index, BottomNavigationItem item) =>
        item.Active
        || (ActiveIndex is not null && ActiveIndex == index)
        || (ActiveHref is not null && string.Equals(item.Href, ActiveHref, StringComparison.OrdinalIgnoreCase));

    private Task Select(BottomNavigationItem item) => OnNavigate.InvokeAsync(item);
}
