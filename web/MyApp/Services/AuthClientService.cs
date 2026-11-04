using System.Net.Http.Json;
using System.Text.Json;
using MyApp.Models.Auth;
using static System.Net.WebRequestMethods;

namespace MyApp.Contracts.Services;

public class AuthClientService(HttpClient http) : IAuthClientService
{

    public string GoogleLoginUrl => new Uri(http.BaseAddress!, "api/auth/google/login").ToString();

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
