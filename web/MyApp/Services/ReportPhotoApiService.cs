using System.Net.Http.Json;
using MyApp.Models;

namespace MyApp.Services;

public sealed class ReportPhotoApiService(HttpClient httpClient)
{
    private const string Resource = "api/report-photos";

    public async Task<IReadOnlyList<ReportPhotoModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);
        return await ApiResponse.ReadAsync<List<ReportPhotoModel>>(response, cancellationToken) ?? [];
    }
}
