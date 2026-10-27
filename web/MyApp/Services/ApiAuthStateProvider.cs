using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using MyApp.Contracts.Services;
using MyApp.Models.Auth;

namespace MyApp.Services;

public class ApiAuthStateProvider(IAuthClientService authClient) : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private AuthenticationState? current;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (current is not null)
        {
            return current;
        }

        CurrentUser? user = await authClient.GetCurrentUserAsync();
        current = user is null ? Anonymous : BuildState(user);
        return current;
    }

    public async Task LogoutAsync()
    {
        await authClient.LogoutAsync();
        current = Anonymous;
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static AuthenticationState BuildState(CurrentUser user)
    {
        List<Claim> claims = new()
        {
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        ClaimsIdentity identity = new(claims, "session", ClaimTypes.Name, ClaimTypes.Role);
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }
}
