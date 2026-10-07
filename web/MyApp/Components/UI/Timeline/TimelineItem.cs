namespace MyApp.Components.UI;

/// <summary>Paso de un <see cref="Timeline"/>. No sabe que representa el paso.</summary>
public sealed class TimelineItem
{
    /// <summary>Titulo del paso.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Detalle del paso.</summary>
    public string? Description { get; set; }

    /// <summary>Fecha u hora, tal cual se muestre en la pagina.</summary>
    public string? Timestamp { get; set; }

    /// <summary>Estado visual del paso.</summary>
    public TimelineState State { get; set; } = TimelineState.Pending;
}