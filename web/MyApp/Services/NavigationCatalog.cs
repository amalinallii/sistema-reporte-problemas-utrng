using System.Security.Claims;
using MyApp.Components.UI;
using MyApp.Models.Auth;
using MyApp.Models.Navigation;

namespace MyApp.Services;

/// <summary>
/// Fuente unica de los enlaces de navegacion. El sidebar y la barra inferior
/// consumen el mismo catalogo, filtrado por el rol de la sesion.
/// </summary>
public static class NavigationCatalog
{
    private static readonly IReadOnlyList<NavigationItem> AdminItems =
    [
        new("Administración", UiIcon.Settings, "admin", MobileHighlight: true),
        new("Mapa", UiIcon.Pin, "mapa"),
        new("Perfil", UiIcon.User, "perfil"),
    ];

    private static readonly IReadOnlyList<NavigationItem> MaintainerItems =
    [
        new("Mis tareas", UiIcon.Tool, "mantenimiento", MobileHighlight: true),
        new("Mapa", UiIcon.Pin, "mapa"),
        new("Perfil", UiIcon.User, "perfil"),
    ];

    private static readonly IReadOnlyList<NavigationItem> UserItems =
    [
        new("Reportar", UiIcon.Send, "reportar", MobileHighlight: true, AriaLabel: "Crear nuevo reporte"),
        new("Mapa", UiIcon.Pin, "mapa"),
        new("Perfil", UiIcon.User, "perfil"),
    ];

    private static readonly IReadOnlyList<NavigationItem> PublicItems =
    [
        new("Inicio", UiIcon.Home, ""),
        new("Mapa", UiIcon.Pin, "mapa"),
        new("Iniciar sesión", UiIcon.User, "login"),
    ];

    public static IReadOnlyList<NavigationItem> For(ClaimsPrincipal? user)
    {
        string? role = user?.FindFirst(ClaimTypes.Role)?.Value;

        return role switch
        {
            Roles.Admin => AdminItems,
            Roles.Maintainer => MaintainerItems,
            Roles.User => UserItems,
            _ => PublicItems
        };
    }

    public static IReadOnlyList<NavigationItem> ForMobile(ClaimsPrincipal? user)
    {
        List<NavigationItem> items = [.. For(user)];
        NavigationItem? highlighted = items.FirstOrDefault(item => item.MobileHighlight);

        if (highlighted is null || items.Count < 3)
        {
            return items;
        }

        items.Remove(highlighted);
        items.Insert(1, highlighted);

        return items;
    }

    public static string HomeHref(ClaimsPrincipal? user)
    {
        string? role = user?.FindFirst(ClaimTypes.Role)?.Value;
        return role is null ? string.Empty : Roles.HomeFor(role);
    }
}
