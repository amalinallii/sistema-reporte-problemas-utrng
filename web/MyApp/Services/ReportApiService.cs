using System.Net.Http.Json;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Cliente HTTP de los reportes (<c>api/reports</c>).
/// </summary>
public sealed class ReportApiService(HttpClient httpClient)
{
    private const string Resource = "api/reports";

    /// <summary>Devuelve los reportes visibles para el usuario autenticado.</summary>
    public async Task<IReadOnlyList<ReportModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);

        return await ApiResponse.ReadAsync<List<ReportModel>>(response, cancellationToken) ?? [];
    }

    /// <summary>Devuelve un reporte por su identificador.</summary>
    public async Task<ReportModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"{Resource}/{id}", cancellationToken);

        return await ApiResponse.ReadAsync<ReportModel>(response, cancellationToken);
    }

    /// <summary>Registra un reporte nuevo y devuelve el creado, con su folio.</summary>
    public async Task<ReportModel?> CreateAsync(
        CreateReportRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(Resource, request, cancellationToken);

        return await ApiResponse.ReadAsync<ReportModel>(response, cancellationToken);
    }
}
