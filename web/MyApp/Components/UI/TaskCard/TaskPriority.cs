namespace MyApp.Components.UI;

/// <summary>
/// Prioridad de <see cref="TaskCard"/>. Solo decide el color del filete
/// izquierdo: el significado completo lo pone quien la usa.
/// </summary>
public enum TaskPriority
{
    /// <summary>Sin acento.</summary>
    None,
    /// <summary>Filete rojo.</summary>
    High,
    /// <summary>Filete ambar.</summary>
    Medium,
    /// <summary>Filete gris.</summary>
    Low,
}