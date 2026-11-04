using Microsoft.AspNetCore.Components;
using MyApp.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace MyApp.Components;

public partial class LogoutButton
{
    [Inject]
    private ApiAuthStateProvider AuthState { get; set; } = default!;
    [Inject]
    private NavigationManager Nav { get; set; } = default!;

    private async Task CerrarSesionAsync()
    {
        await AuthState.LogoutAsync();
        Nav.NavigateTo("login", replace: true);
    }
}
