namespace MyApp.Models;

/// <summary>
/// Tipo de problema tal como lo devuelve la API (<c>GET /api/problem-types</c>).
/// La especialidad viene aplanada para agrupar el catalogo en el formulario.
/// </summary>
public sealed class ProblemTypeModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid SpecialtyId { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public int DefaultPriority { get; set; }
}
