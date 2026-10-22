using System.Net.Http.Json;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Cliente HTTP de la API de ubicaciones (<c>api/locations</c>).
/// </summary>
public sealed class LocationApiService(HttpClient httpClient)
{
    private const string Resource = "api/locations";

    /// <summary>Devuelve las ubicaciones guardadas, de la más reciente a la más antigua.</summary>
    public async Task<IReadOnlyList<LocationModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);

        return await ApiResponse.ReadAsync<List<LocationModel>>(response, cancellationToken) ?? [];
    }

    /// <summary>Guarda una ubicación nueva y devuelve la creada.</summary>
    public async Task<LocationModel?> CreateAsync(CreateLocationRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(Resource, request, cancellationToken);

        return await ApiResponse.ReadAsync<LocationModel>(response, cancellationToken);
    }
}
