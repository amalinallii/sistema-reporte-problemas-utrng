namespace MyApp.Components.UI;

/// <summary>Pestana de <see cref="Tabs"/>. Configuracion, no estado.</summary>
public sealed class TabItem
{
    /// <summary>Texto de la pestaña.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Icono opcional antes del texto.</summary>
    public UiIcon? Icon { get; set; }

    /// <summary>Cantidad a mostrar en el chip de la pestaña.</summary>
    public int? Count { get; set; }

    /// <summary>Impide seleccionar la pestaña.</summary>
    public bool Disabled { get; set; }

    /// <summary>Nombre accesible cuando el texto no basta.</summary>
    public string? AriaLabel { get; set; }
}