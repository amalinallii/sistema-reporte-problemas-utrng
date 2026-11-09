using Api.DTOs;
using Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace Api.Mappings;

[Mapper]
public partial class NotificationMapper
{
    public partial NotificationDto ToDto(Notification notification);

    [MapperIgnoreTarget(nameof(Notification.Id))]
    [MapperIgnoreTarget(nameof(Notification.CreatedAt))]
    [MapperIgnoreTarget(nameof(Notification.ReadAt))]
    [MapperIgnoreTarget(nameof(Notification.Report))]
    public partial Notification ToEntity(CreateNotificationRequest request);

    [MapperIgnoreTarget(nameof(Notification.Id))]
    [MapperIgnoreTarget(nameof(Notification.UserId))]
    [MapperIgnoreTarget(nameof(Notification.ReportId))]
    [MapperIgnoreTarget(nameof(Notification.CreatedAt))]
    [MapperIgnoreTarget(nameof(Notification.ReadAt))]
    [MapperIgnoreTarget(nameof(Notification.Report))]
    public partial void Update(UpdateNotificationRequest request, Notification notification);
}