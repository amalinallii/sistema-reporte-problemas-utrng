using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Cliente HTTP del catalogo de tipos de problema (<c>api/problem-types</c>).
/// </summary>
public sealed class ProblemTypeApiService(HttpClient httpClient)
{
    private const string Resource = "api/problem-types";

    /// <summary>Devuelve los tipos activos, ordenados por especialidad y nombre.</summary>
    public async Task<IReadOnlyList<ProblemTypeModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(Resource, cancellationToken);

        return await ApiResponse.ReadAsync<List<ProblemTypeModel>>(response, cancellationToken) ?? [];
    }
}
