using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MyApp.Contracts.Services;
using MyApp.Models.Auth;

namespace MyApp.Pages.Auth;

public partial class Login
{
    [Inject] private IAuthClientService AuthClient { get; set; } = default!;
    [Inject] private AuthenticationStateProvider AuthState { get; set; } = default!;
    [Inject] private NavigationManager Nav { get; set; } = default!;

    [Parameter, SupplyParameterFromQuery(Name = "error")]
    public string? ErrorCode { get; set; }

    private bool modoRegistro;

    public string GoogleUrl => AuthClient.GoogleLoginUrl;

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

        if (state.User.Identity?.IsAuthenticated == true && role is not null)
        {
            Nav.NavigateTo(Roles.HomeFor(role), replace: true);
        }
    }

    private void MostrarAcceso()
    {
        modoRegistro = false;
    }

    private void MostrarRegistro()
    {
        modoRegistro = true;
    }
}
