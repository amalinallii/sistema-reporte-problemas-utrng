using MyApp.Components.UI;

namespace MyApp.Models.Navigation;

public sealed record NavigationItem(
    string Label,
    UiIcon Icon,
    string Href,
    bool MobileHighlight = false,
    string? AriaLabel = null);
