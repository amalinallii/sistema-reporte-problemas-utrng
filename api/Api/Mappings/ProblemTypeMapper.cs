using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

/// <summary>
/// Mapeo ProblemType -> DTO generado por Mapperly. La especialidad se aplana
/// para que el cliente pueda agrupar el catalogo sin otra llamada.
/// </summary>
[Mapper]
public partial class ProblemTypeMapper
{
    [MapProperty(
        nameof(ProblemType.Specialty) + "." + nameof(Specialty.Name),
        nameof(ProblemTypeDto.SpecialtyName))]
    public partial ProblemTypeDto ToDto(ProblemType problemType);
}
