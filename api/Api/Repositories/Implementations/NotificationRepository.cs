using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext dbContext;

    public NotificationRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Notification>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Notifications
            .AsNoTracking()
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Notification>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Notifications
            .AsNoTracking()
            .FirstOrDefaultAsync(notification => notification.Id == id, cancellationToken);

    public async Task<Guid> AddAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync(cancellationToken);
        return notification.Id;
    }

    public async Task UpdateAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        dbContext.Notifications.Update(notification);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.Notifications.FindAsync(new object[] { id }, cancellationToken);
        if (notification is null)
        {
            return false;
        }

        dbContext.Notifications.Remove(notification);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}