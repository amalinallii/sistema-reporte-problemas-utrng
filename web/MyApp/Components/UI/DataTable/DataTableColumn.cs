namespace MyApp.Components.UI;

/// <summary>Columna de <c>DataTable</c>. Configuracion, no estado.</summary>
public sealed class DataTableColumn
{
    /// <summary>Texto del encabezado.</summary>
    public string Header { get; set; } = string.Empty;

    /// <summary>Alinea el encabezado a la derecha, para cifras o acciones.</summary>
    public bool AlignEnd { get; set; }

    /// <summary>Ancho CSS opcional, por ejemplo "120px" o "20%".</summary>
    public string? Width { get; set; }
}
