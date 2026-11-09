using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Button
{
    /// <summary>Variante visual.</summary>
    [Parameter]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    /// <summary>Tipo del <c>button</c>. "button" por defecto para no enviar formularios.</summary>
    [Parameter]
    public string Type { get; set; } = "button";

    /// <summary>Deshabilita el control. Se refleja en el atributo nativo.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Destino. Con este valor se renderiza un enlace en vez de un boton.</summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>Icono opcional a la izquierda del texto.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Pone el icono a la derecha del texto.</summary>
    [Parameter]
    public bool IconTrailing { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 18;

    /// <summary>Se dispara al pulsar. Ignorado si <see cref="Disabled"/> es true.</summary>
    [Parameter]
    public EventCallback OnClick { get; set; }

    /// <summary>Texto del boton.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => $"ui-button ui-button--{Variant.ToString().ToLowerInvariant()}";

    private RenderFragment Body => builder =>
    {
        if (Icon is UiIcon leading && !IconTrailing)
        {
            builder.OpenComponent<Icon>(0);
            builder.AddAttribute(1, "Name", leading);
            builder.AddAttribute(2, "Size", IconSize);
            builder.CloseComponent();
        }

        if (ChildContent is not null)
        {
            builder.OpenElement(3, "span");
            builder.AddAttribute(4, "class", "ui-button__label");
            builder.AddContent(5, ChildContent);
            builder.CloseElement();
        }

        if (Icon is UiIcon trailing && IconTrailing)
        {
            builder.OpenComponent<Icon>(6);
            builder.AddAttribute(7, "Name", trailing);
            builder.AddAttribute(8, "Size", IconSize);
            builder.CloseComponent();
        }
    };
}
