using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using MyApp.Services;

namespace MyApp.Layout;

public partial class NavMenu
{
    /// <summary>Se dispara cuando el usuario elige un destino o cierra el menu.</summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    /// <summary>Cuando es true, el menu se muestra solo con iconos (sin texto).</summary>
    [Parameter]
    public bool Collapsed { get; set; }

    private static string HomeHref(ClaimsPrincipal user) => NavigationCatalog.HomeHref(user);

    private Task CloseAsync() => OnClose.InvokeAsync();
}
