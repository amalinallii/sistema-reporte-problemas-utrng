using MyApp.Models;

namespace MyApp.Helpers;

/// <summary>
/// Textos de presentacion de las ubicaciones. La API devuelve el enum
/// <see cref="AreaType"/>; aqui se traduce a una etiqueta legible.
/// </summary>
public static class LocationFormatting
{
    public static string FormatAreaType(AreaType areaType) => areaType switch
    {
        AreaType.AreaComun => "Área común",
        AreaType.Cafeteria => "Cafetería",
        _ => areaType.ToString(),
    };

    /// <summary>Nombre corto para listas y selectores.</summary>
    public static string Label(LocationModel location)
        => string.IsNullOrWhiteSpace(location.Description)
            ? FormatAreaType(location.AreaType)
            : location.Description;

    /// <summary>Titulo del marcador del mapa, con el tipo de area y la descripcion.</summary>
    public static string MarkerTitle(LocationModel location)
        => string.IsNullOrWhiteSpace(location.Description)
            ? FormatAreaType(location.AreaType)
            : $"{FormatAreaType(location.AreaType)} — {location.Description}";
}
