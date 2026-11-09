using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using MyApp.Components.UI;
using MyApp.Models.Navigation;
using MyApp.Services;

namespace MyApp.Layout;

public partial class MobileNav : IDisposable
{
    [Inject] private NavigationManager Nav { get; set; } = default!;

    private IReadOnlyList<BottomNavigationItem> BuildItems(ClaimsPrincipal? user)
        => NavigationCatalog.ForMobile(user)
            .Select(item => new BottomNavigationItem
            {
                Label = item.Label,
                Icon = item.Icon,
                Href = item.Href,
                AriaLabel = item.AriaLabel,
                Active = IsActive(item.Href)
            })
            .ToList();

    private static int? HighlightIndexFor(ClaimsPrincipal? user)
    {
        IReadOnlyList<NavigationItem> items = NavigationCatalog.ForMobile(user);

        for (int index = 0; index < items.Count; index++)
        {
            if (items[index].MobileHighlight)
            {
                return index;
            }
        }

        return null;
    }

    protected override void OnInitialized()
    {
        Nav.LocationChanged += OnLocationChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        InvokeAsync(StateHasChanged);
    }

    private bool IsActive(string route)
    {
        string path = Nav.ToBaseRelativePath(Nav.Uri).Split('?', '#')[0].TrimEnd('/');

        return route.Length == 0
            ? path.Length == 0
            : path.StartsWith(route, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        Nav.LocationChanged -= OnLocationChanged;
    }
}
