using System.Security.Claims;
using Api.DTOs.Auth;

namespace Api.Services.Contracts;

public interface IAuthService
{
    Task<GoogleLoginResult> SignInWithGoogleAsync(ClaimsPrincipal googlePrincipal);
    Task<CurrentUserDto?> GetCurrentUserAsync(ClaimsPrincipal principal);
    Task<bool> UpdatePhoneAsync(ClaimsPrincipal principal, string? phoneNumber);
}
