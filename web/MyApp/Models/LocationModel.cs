namespace MyApp.Models;

/// <summary>
/// Ubicación tal como la devuelve la API (<c>GET /api/locations</c>).
/// </summary>
public sealed class LocationModel
{
    public Guid Id { get; set; }

    public AreaType AreaType { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? PhotoUrl { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Cuerpo de <c>POST /api/locations</c>.
/// </summary>
public sealed class CreateLocationRequest
{
    public AreaType AreaType { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? PhotoUrl { get; set; }

    public string? Description { get; set; }
}
