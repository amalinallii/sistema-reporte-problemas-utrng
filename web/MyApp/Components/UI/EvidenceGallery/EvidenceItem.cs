namespace MyApp.Components.UI;

/// <summary>
/// Evidencia de una <c>EvidenceGallery</c>. Solo la direccion de la imagen y
/// su texto: el componente no descarga ni guarda nada.
/// </summary>
public sealed class EvidenceItem
{
    /// <summary>Direccion de la imagen.</summary>
    public string Src { get; set; } = string.Empty;

    /// <summary>Texto alternativo. Describe la imagen, no la repeats.</summary>
    public string Alt { get; set; } = string.Empty;

    /// <summary>Pie de foto opcional.</summary>
    public string? Caption { get; set; }

    /// <summary>Icono de esquina, por ejemplo para marcar un tipo.</summary>
    public UiIcon? Icon { get; set; }
}