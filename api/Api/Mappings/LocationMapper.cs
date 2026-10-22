using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

/// <summary>
/// Mapeo Location &lt;-&gt; DTO generado por Mapperly en tiempo de compilación.
/// </summary>
[Mapper]
public partial class LocationMapper
{
    [MapperIgnoreSource(nameof(Location.Reports))]
    [MapperIgnoreSource(nameof(Location.UpdatedAt))]
    public partial LocationDto ToDto(Location location);

    [MapperIgnoreTarget(nameof(Location.Id))]
    [MapperIgnoreTarget(nameof(Location.CreatedAt))]
    [MapperIgnoreTarget(nameof(Location.UpdatedAt))]
    [MapperIgnoreTarget(nameof(Location.Reports))]
    public partial Location ToEntity(CreateLocationRequest request);
}
