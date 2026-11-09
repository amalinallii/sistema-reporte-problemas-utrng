using System.Net.Http.Json;
using MyApp.Models;

namespace MyApp.Services;

public sealed class NotificationApiService(HttpClient httpClient)
{
    private const string Resource = "api/notifications";

    public async Task<IReadOnlyList<NotificationModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);
        return await ApiResponse.ReadAsync<List<NotificationModel>>(response, cancellationToken) ?? [];
    }
}
