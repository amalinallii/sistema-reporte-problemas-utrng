using Api.Common.Errors;
using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;
using Domain.Entities;

namespace Api.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository repository;
    private readonly NotificationMapper mapper;

    public NotificationService(INotificationRepository repository, NotificationMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<NotificationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var notifications = await repository.GetAllAsync(cancellationToken);
        return notifications.Select(mapper.ToDto).ToList();
    }

    public async Task<IReadOnlyList<NotificationDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var notifications = await repository.GetByUserIdAsync(userId, cancellationToken);
        return notifications.Select(mapper.ToDto).ToList();
    }

    public async Task<NotificationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = await repository.GetByIdAsync(id, cancellationToken);
        return notification is null ? null : mapper.ToDto(notification);
    }

    public async Task<NotificationDto> CreateAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default)
    {
        var notification = mapper.ToEntity(request);
        notification.Id = Guid.NewGuid();
        notification.CreatedAt = DateTime.UtcNow;
        notification.Read = false;
        notification.ReadAt = null;

        await repository.AddAsync(notification, cancellationToken);
        return mapper.ToDto(notification);
    }

    public async Task<NotificationDto> UpdateAsync(Guid id, UpdateNotificationRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw ApiException.NotFound();
        }

        if (request.Message is not null)
        {
            existing.Message = request.Message;
        }

        if (request.Type.HasValue)
        {
            existing.Type = request.Type.Value;
        }

        if (request.Read.HasValue)
        {
            existing.Read = request.Read.Value;
            existing.ReadAt = request.Read.Value ? DateTime.UtcNow : null;
        }

        await repository.UpdateAsync(existing, cancellationToken);
        return mapper.ToDto(existing);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw ApiException.NotFound();
        }
    }
}