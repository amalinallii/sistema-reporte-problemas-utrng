using System.Security.Claims;
using Api.DTOs.Auth;

namespace Api.Services.Contracts;

public interface IAuthService
{
    Task<GoogleLoginResult> SignInWithGoogleAsync(ClaimsPrincipal googlePrincipal);

    CurrentUserDto GetCurrentUser(ClaimsPrincipal principal);
}
