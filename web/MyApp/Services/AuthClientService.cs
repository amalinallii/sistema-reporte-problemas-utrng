using System.Net.Http.Json;
using System.Text.Json;
using MyApp.Models.Auth;
using static System.Net.WebRequestMethods;

namespace MyApp.Contracts.Services;

public class AuthClientService(HttpClient http) : IAuthClientService
{

    public string GoogleLoginUrl => BuildUrl("api/auth/google/login");

    public string DevAdminLoginUrl => BuildUrl("api/auth/dev-login");

    public string DevMaintainerLoginUrl => BuildUrl("api/auth/dev-login-maintainer");

    public string DevUserLoginUrl => BuildUrl("api/auth/dev-login-user");

    public async Task<CurrentUser?> GetCurrentUserAsync()
    {
        try
        {
            HttpResponseMessage response = await http.GetAsync("api/auth/me");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<CurrentUser>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await http.PostAsync("api/auth/logout", null);
        }
        catch (HttpRequestException)
        {
           
        }
    }
    private string BuildUrl(string path) => new Uri(http.BaseAddress!, path).ToString();

    public async Task<string?> UpdatePhoneAsync(string? phoneNumber)
    {
        try
        {
            HttpResponseMessage response = await http.PutAsJsonAsync("api/auth/me/phone", new { PhoneNumber = phoneNumber });
            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            ApiError? error = await response.Content.ReadFromJsonAsync<ApiError>();
            return error?.Message ?? "No se pudo guardar el teléfono.";
        }
        catch (HttpRequestException)
        {
            return "No se pudo conectar con el servidor. Intenta más tarde.";
        }
        catch (JsonException)
        {
            return "No se pudo guardar el teléfono.";
        }
    }
}
