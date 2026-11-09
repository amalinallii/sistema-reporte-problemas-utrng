using System.ComponentModel.DataAnnotations;

namespace Api.DTOs;

public sealed class SpecialtyDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool Active { get; init; }
}

public sealed class CreateSpecialtyRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres.")]
    public string Name { get; init; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no debe superar los 500 caracteres.")]
    public string? Description { get; init; }

    public bool Active { get; init; } = true;
}

public sealed class UpdateSpecialtyRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres.")]
    public string Name { get; init; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no debe superar los 500 caracteres.")]
    public string? Description { get; init; }

    public bool Active { get; init; } = true;
}