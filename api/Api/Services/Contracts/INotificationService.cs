using Api.DTOs;

namespace Api.Services.Contracts;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<NotificationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NotificationDto> CreateAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default);

    Task<NotificationDto> UpdateAsync(Guid id, UpdateNotificationRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}