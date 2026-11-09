using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

/// <summary>
/// Mapeo Report -> DTO generado por Mapperly. Los datos de ubicación,
/// problema y especialidad se aplanan para que el cliente no tenga que
/// resolver las relaciones.
/// </summary>
[Mapper]
public partial class ReportMapper
{
    [MapProperty(
        nameof(Report.Location) + "." + nameof(Location.Description),
        nameof(ReportDto.LocationDescription))]
    [MapProperty(
        nameof(Report.ProblemType) + "." + nameof(ProblemType.Name),
        nameof(ReportDto.ProblemTypeName))]
    [MapProperty(
        nameof(Report.Specialty) + "." + nameof(Specialty.Name),
        nameof(ReportDto.SpecialtyName))]
    [MapProperty(nameof(Report.ReportPhotos), nameof(ReportDto.Photos))]
    [MapperIgnoreSource(nameof(Report.ReportTechnicians))]
    [MapperIgnoreSource(nameof(Report.ReportHistories))]
    [MapperIgnoreSource(nameof(Report.Notifications))]
    public partial ReportDto ToDto(Report report);

    [MapperIgnoreSource(nameof(ReportPhoto.Report))]
    public partial ReportPhotoDto ToDto(ReportPhoto photo);
}
