using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Api.DTOs;

public sealed class LocationDto
{
    public Guid Id { get; init; }

    public AreaTypeEnum AreaType { get; init; }

    public decimal? Latitude { get; init; }

    public decimal? Longitude { get; init; }

    public string? PhotoUrl { get; init; }

    public string? Description { get; init; }

    public DateTime CreatedAt { get; init; }
}

public sealed class CreateLocationRequest
{
    [EnumDataType(typeof(AreaTypeEnum), ErrorMessage = "El tipo de área no es válido.")]
    public AreaTypeEnum AreaType { get; init; }

    [Range(-90, 90, ErrorMessage = "La latitud debe estar entre -90 y 90.")]
    public decimal? Latitude { get; init; }

    [Range(-180, 180, ErrorMessage = "La longitud debe estar entre -180 y 180.")]
    public decimal? Longitude { get; init; }

    [StringLength(500, ErrorMessage = "La URL de la foto no debe superar los 500 caracteres.")]
    public string? PhotoUrl { get; init; }

    [StringLength(500, ErrorMessage = "La descripción no debe superar los 500 caracteres.")]
    public string? Description { get; init; }
}
