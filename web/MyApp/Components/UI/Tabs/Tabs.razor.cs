using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Tabs
{
    /// <summary>Pestañas a mostrar.</summary>
    [Parameter]
    public IReadOnlyList<TabItem> Items { get; set; } = [];

    /// <summary>Indice de la pestaña activa. Usar con <c>@bind-SelectedIndex</c>.</summary>
    [Parameter]
    public int SelectedIndex { get; set; }

    /// <summary>Notifica el cambio de pestaña.</summary>
    [Parameter]
    public EventCallback<int> SelectedIndexChanged { get; set; }

    /// <summary>Nombre accesible de la barra.</summary>
    [Parameter]
    public string AriaLabel { get; set; } = "Pestañas";

    /// <summary>
    /// Id del panel que muestra la pagina. Con el, la pestaña activa declara
    /// a que region controla.
    /// </summary>
    [Parameter]
    public string? PanelId { get; set; }

    /// <summary>Prefijo de los ids de cada pestaña. Si no se indica se genera uno.</summary>
    [Parameter]
    public string? Id { get; set; }

    private string TabListId { get; set; } = string.Empty;

    private Dictionary<int, ElementReference> TabReferences { get; } = [];

    protected override void OnInitialized()
    {
        TabListId = Id ?? $"ui-tabs-{Guid.NewGuid():N}";
    }

    protected override void OnParametersSet()
    {
        // Las referencias son de la vuelta anterior: si la lista encogio, sus
        // indices ya no apuntan al mismo boton.
        TabReferences.Clear();
    }

    private static string TabCssClass(bool selected) =>
        selected ? "ui-tab ui-tab--active" : "ui-tab";

    private string TabId(int index) => $"{TabListId}-tab-{index}";

    private async Task SelectAsync(int index)
    {
        if (index < 0 || index >= Items.Count || index == SelectedIndex || Items[index].Disabled)
        {
            return;
        }

        await SelectedIndexChanged.InvokeAsync(index);
        await FocusAsync(index);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e, int index)
    {
        if (Items.Count == 0)
        {
            return;
        }

        var target = e.Key switch
        {
            "ArrowRight" => (index + 1) % Items.Count,
            "ArrowLeft" => (index - 1 + Items.Count) % Items.Count,
            "Home" => 0,
            "End" => Items.Count - 1,
            _ => -1,
        };

        if (target >= 0)
        {
            // SelectAsync ya deja el foco en la pestana destino.
            await SelectAsync(target);
        }
    }

    private async Task FocusAsync(int index)
    {
        if (TabReferences.TryGetValue(index, out var reference))
        {
            await reference.FocusAsync();
        }
    }
}
