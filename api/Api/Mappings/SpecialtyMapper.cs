using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

[Mapper]
public partial class SpecialtyMapper
{
    public partial SpecialtyDto ToDto(Specialty specialty);

    [MapperIgnoreTarget(nameof(Specialty.Id))]
    [MapperIgnoreTarget(nameof(Specialty.ProblemTypes))]
    [MapperIgnoreTarget(nameof(Specialty.UserSpecialties))]
    public partial Specialty ToEntity(CreateSpecialtyRequest request);

    [MapperIgnoreTarget(nameof(Specialty.Id))]
    [MapperIgnoreTarget(nameof(Specialty.ProblemTypes))]
    [MapperIgnoreTarget(nameof(Specialty.UserSpecialties))]
    public partial void Update(UpdateSpecialtyRequest request, Specialty specialty);
}