using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class StatCard
{
    /// <summary>Cifra o texto a destacar.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Que significa la cifra.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Color de acento.</summary>
    [Parameter]
    public StatVariant Variant { get; set; } = StatVariant.Default;

    /// <summary>Icono opcional.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Lado del icono, en pixeles.</summary>
    [Parameter]
    public int IconSize { get; set; } = 20;

    private string CssClass => $"ui-stat-card ui-stat-card--{Variant.ToString().ToLowerInvariant()}";
}
