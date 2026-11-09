using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class TaskCard
{
    /// <summary>Codigo o referencia, sobre el titulo.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Titulo de la tarea.</summary>
    [Parameter]
    public string Title { get; set; } = string.Empty;

    /// <summary>Detalle. Se recorta a dos lineas; el texto completo sigue disponible para lectores.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>Estado, mostrado como <see cref="Badge"/>.</summary>
    [Parameter]
    public string? Status { get; set; }

    /// <summary>Variante del <see cref="Badge"/> de estado. Por defecto, Info.</summary>
    [Parameter]
    public BadgeVariant? StatusVariant { get; set; }

    /// <summary>Solo cambia el filete izquierdo de la tarjeta.</summary>
    [Parameter]
    public TaskPriority Priority { get; set; } = TaskPriority.None;

    /// <summary>Lugar, con icono de ubicacion.</summary>
    [Parameter]
    public string? Location { get; set; }

    /// <summary>Fecha u hora, con icono de reloj.</summary>
    [Parameter]
    public string? Timestamp { get; set; }

    /// <summary>Icono de la cabecera.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>Acciones de la tarea. Las define quien usa el componente.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }

    /// <summary>Contenido adicional bajo las acciones.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private BadgeVariant StatusVariantValue => StatusVariant ?? BadgeVariant.Info;

    private string CssClass => $"ui-task-card ui-task-card--{Priority.ToString().ToLowerInvariant()}";
}
