using System.Net.Http.Json;
using MyApp.Models;

namespace MyApp.Services;

public sealed class SpecialtyApiService(HttpClient httpClient)
{
    private const string Resource = "api/specialties";

    public async Task<IReadOnlyList<SpecialtyModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);
        return await ApiResponse.ReadAsync<List<SpecialtyModel>>(response, cancellationToken) ?? [];
    }
}
