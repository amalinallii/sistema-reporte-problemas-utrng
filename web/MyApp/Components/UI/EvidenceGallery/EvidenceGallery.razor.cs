using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class EvidenceGallery
{
    /// <summary>Evidencias a mostrar.</summary>
    [Parameter]
    public IReadOnlyList<EvidenceItem> Items { get; set; } = [];
}
