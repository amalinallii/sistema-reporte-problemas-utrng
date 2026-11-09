using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Icon
{
    /// <summary>Que icono se dibuja.</summary>
    [Parameter]
    public UiIcon Name { get; set; }

    /// <summary>Lado del cuadrado, en pixeles. La guia trabaja entre 16 y 28.</summary>
    [Parameter]
    public int Size { get; set; } = 20;

    /// <summary>
    /// Clase extra para el svg. Se agrega a la del componente, nunca la
    /// reemplaza, para que el estilo scopeado siga aplicando.
    /// </summary>
    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Nombre accesible. Sin este valor el icono queda oculto para
    /// lectores de pantalla, que es lo correcto cuando el texto que lo
    /// acompaña ya dice lo mismo.
    /// </summary>
    [Parameter]
    public string? Title { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => Class is null ? "ui-icon" : $"ui-icon {Class}";

    private string? AriaHidden => Title is null ? "true" : null;

    private string? Role => Title is null ? null : "img";
}
