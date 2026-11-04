using MyApp.Models.Auth;

namespace MyApp.Contracts.Services;

public interface IAuthClientService
{
    string GoogleLoginUrl { get; }
    Task<CurrentUser?> GetCurrentUserAsync();
    Task LogoutAsync();
    Task<string?> UpdatePhoneAsync(string? phoneNumber);

}
