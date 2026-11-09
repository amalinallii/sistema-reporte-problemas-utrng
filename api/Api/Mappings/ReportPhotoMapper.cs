using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

[Mapper]
public partial class ReportPhotoMapper
{
    public partial ReportPhotoDto ToDto(ReportPhoto photo);

    [MapperIgnoreTarget(nameof(ReportPhoto.Id))]
    [MapperIgnoreTarget(nameof(ReportPhoto.UploadedAt))]
    [MapperIgnoreTarget(nameof(ReportPhoto.Report))]
    public partial ReportPhoto ToEntity(CreateReportPhotoRequest request);

    [MapperIgnoreTarget(nameof(ReportPhoto.Id))]
    [MapperIgnoreTarget(nameof(ReportPhoto.ReportId))]
    [MapperIgnoreTarget(nameof(ReportPhoto.UploadedAt))]
    [MapperIgnoreTarget(nameof(ReportPhoto.Report))]
    public partial void Update(UpdateReportPhotoRequest request, ReportPhoto photo);
}