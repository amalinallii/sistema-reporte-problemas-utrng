using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Layout;

public partial class MainLayout
{
    [Inject] private ThemeService Themes { get; set; } = default!;
    [Inject] private IJSRuntime Js { get; set; } = default!;
    [Inject] private AuthenticationStateProvider AuthState { get; set; } = default!;

    private IJSObjectReference? layoutModule;
    private bool navOpen;
    private bool navReady;
    private bool isDesktop;

    public string UserName { get; set; } = "Admin General";
    public string UserEmail { get; set; } = "admin@utrng.edu.mx";

    private string NavExpanded => navOpen ? "true" : "false";

    private string NavAction => navOpen ? "Cerrar menú" : "Abrir menú";

    private string ProfileLabel => $"Ver el perfil de {UserName}";

    private void ToggleNav() => navOpen = !navOpen;

    private void CloseNav()
    {
        if (!isDesktop)
        {
            navOpen = false;
        }
    }

    private UiIcon ThemeActionIcon => Themes.Current == Theme.Dark ? UiIcon.Sun : UiIcon.Moon;

    private string ThemeAction => Themes.Current == Theme.Dark
        ? "Cambiar a modo claro"
        : "Cambiar a modo oscuro";

    protected override async Task OnInitializedAsync()
    {
        Themes.Changed += OnThemeChanged;

        await Themes.InitializeAsync();

        AuthenticationState state = await AuthState.GetAuthenticationStateAsync();
        if (state.User.Identity?.IsAuthenticated == true)
        {
            UserName = state.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? UserName;
            UserEmail = state.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? UserEmail;
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            layoutModule = await Js.InvokeAsync<IJSObjectReference>("import", "./js/layout.js");
            isDesktop = await layoutModule.InvokeAsync<bool>("isDesktop");
            navOpen = isDesktop;
        }
        catch (JSException)
        {
            // Sin JS el layout sigue funcionando con el estado inicial.
        }

        navReady = true;
        StateHasChanged();
    }

    private void OnThemeChanged() => _ = InvokeAsync(StateHasChanged);

    private Task ToggleThemeAsync() => Themes.ToggleAsync();

    public async ValueTask DisposeAsync()
    {
        Themes.Changed -= OnThemeChanged;

        if (layoutModule is not null)
        {
            await layoutModule.DisposeAsync();
        }
    }
}
