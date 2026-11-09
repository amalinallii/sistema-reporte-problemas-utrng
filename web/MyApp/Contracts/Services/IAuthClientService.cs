using MyApp.Models.Auth;

namespace MyApp.Contracts.Services;

public interface IAuthClientService
{
    string GoogleLoginUrl { get; }
    string DevAdminLoginUrl { get; }
    string DevMaintainerLoginUrl { get; }
    string DevUserLoginUrl { get; }
    Task<CurrentUser?> GetCurrentUserAsync();
    Task LogoutAsync();
    Task<string?> UpdatePhoneAsync(string? phoneNumber);

}
