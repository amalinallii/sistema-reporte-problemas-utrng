using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyApp.Contracts.Services;
using MyApp.Models.Auth;

namespace MyApp.Pages.Auth;

public partial class Login
{
    [Inject]
    private IAuthClientService AuthClient { get; set; } = default!;
    [Inject]
    private AuthenticationStateProvider AuthState { get; set; } = default!;
    [Inject]
    private NavigationManager Nav { get; set; } = default!;
    [Inject]
    private IWebAssemblyHostEnvironment Environment { get; set; } = default!;

    [Parameter, SupplyParameterFromQuery(Name = "error")]
    public string? ErrorCode { get; set; }

    [Parameter, SupplyParameterFromQuery(Name = "nuevo")]
    public string? Nuevo { get; set; }

    private bool cuentaCreada;

    private string GoogleUrl => AuthClient.GoogleLoginUrl;

    private string DevAdminLoginUrl => AuthClient.DevAdminLoginUrl;

    private string DevMaintainerLoginUrl => AuthClient.DevMaintainerLoginUrl;

    private string DevUserLoginUrl => AuthClient.DevUserLoginUrl;

    private bool ShowDevLogin => Environment.IsDevelopment();

    private string? MensajeError => ErrorCode switch
    {
        null or "" => null,
        "dominio" => "Solo puedes entrar con tu cuenta institucional @utrng.edu.mx.",
        "inactivo" => "Tu cuenta está inactiva. Contacta al administrador.",
        _ => "No se pudo iniciar sesión con Google. Intenta de nuevo."
    };

    protected override async Task OnInitializedAsync()
    {
        AuthenticationState state = await AuthState.GetAuthenticationStateAsync();
        string? role = state.User.FindFirst(ClaimTypes.Role)?.Value;

        if (state.User.Identity?.IsAuthenticated != true || role is null)
        {
            return;
        }

        if (Nuevo == "1")
        {
            cuentaCreada = true;
            StateHasChanged();
            await Task.Delay(2500);
        }

        Nav.NavigateTo(Roles.HomeFor(role), replace: true);
    }
}
