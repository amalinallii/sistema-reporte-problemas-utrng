namespace MyApp.Components.UI;

/// <summary>Estado visual de un paso de <see cref="Timeline"/>.</summary>
public enum TimelineState
{
    /// <summary>Ya paso.</summary>
    Completed,
    /// <summary>En curso: el paso actual.</summary>
    Current,
    /// <summary>Aun no ocurre.</summary>
    Pending,
}