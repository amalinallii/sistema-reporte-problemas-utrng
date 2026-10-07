namespace MyApp.Components.UI;

/// <summary>
/// Elemento de la <c>BottomNavigation</c>. Es configuracion, no estado: el
/// estado activo lo decide quien arma la barra.
/// </summary>
public sealed class BottomNavigationItem
{
    /// <summary>Texto bajo el icono.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Icono del elemento.</summary>
    public UiIcon Icon { get; set; }

    /// <summary>
    /// Ruta de destino. Con este valor se renderiza un enlace; sin el, un
    /// boton que solo dispara <c>BottomNavigation.OnNavigate</c>.
    /// </summary>
    public string? Href { get; set; }

    /// <summary>Marca el elemento como activo, sin pasar <c>ActiveHref</c>.</summary>
    public bool Active { get; set; }

    /// <summary>Nombre accesible cuando el texto no basta.</summary>
    public string? AriaLabel { get; set; }
}