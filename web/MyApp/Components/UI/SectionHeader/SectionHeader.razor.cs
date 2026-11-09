using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class SectionHeader
{
    /// <summary>Texto del titulo.</summary>
    [Parameter]
    public string Title { get; set; } = string.Empty;

    /// <summary>Nivel del heading, de 1 a 5. Por defecto 3.</summary>
    [Parameter]
    public int Level { get; set; } = 3;

    /// <summary>Icono opcional antes del titulo.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 18;

    /// <summary>Cantidad a mostrar en el chip. Se ignora si hay <see cref="CountLabel"/>.</summary>
    [Parameter]
    public int? Count { get; set; }

    /// <summary>Texto del chip, por ejemplo "3 fotos". Tiene prioridad sobre <see cref="Count"/>.</summary>
    [Parameter]
    public string? CountLabel { get; set; }

    /// <summary>Contenido a la derecha: filtros, botones, enlaces.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }

    private string? CountText => CountLabel ?? Count?.ToString();

    private RenderFragment Heading => builder =>
    {
        string tag = Level is 1 or 2 or 4 or 5 ? $"h{Level}" : "h3";

        builder.OpenElement(0, tag);
        builder.AddAttribute(1, "class", "ui-section-header__title");
        builder.AddContent(2, Title);
        builder.CloseElement();
    };
}
