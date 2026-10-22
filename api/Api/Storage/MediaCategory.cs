namespace Api.Storage;

/// <summary>
/// Categorías de medios soportadas. Cada valor corresponde a una subcarpeta
/// dentro de la raíz de almacenamiento (<c>Media/Location</c>, <c>Media/Report</c>...).
/// </summary>
public enum MediaCategory
{
    Location = 1,
    Report = 2,
    Evidence = 3
}
