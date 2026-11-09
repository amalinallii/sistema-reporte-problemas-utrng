using Microsoft.AspNetCore.Components;

namespace MyApp.Components.UI;

public partial class MaterialIcon
{
    [Parameter]
    public string Name { get; set; } = string.Empty;

    [Parameter]
    public int Size { get; set; } = 20;
}
