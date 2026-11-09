using Api.Common.Pagination;
using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class LocationRepository : ILocationRepository
{
    private readonly AppDbContext dbContext;

    public LocationRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Locations
            .AsNoTracking()
            .OrderByDescending(location => location.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Location>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        => await dbContext.Locations
            .AsNoTracking()
            .OrderByDescending(location => location.CreatedAt)
            .ToPagedResultAsync(request, cancellationToken);

    public Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Locations
            .AsNoTracking()
            .FirstOrDefaultAsync(location => location.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Locations.AnyAsync(location => location.Id == id, cancellationToken);

    public async Task<Guid> AddAsync(Location location, CancellationToken cancellationToken = default)
    {
        dbContext.Locations.Add(location);
        await dbContext.SaveChangesAsync(cancellationToken);

        return location.Id;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await dbContext.Locations.FindAsync(new object[] { id }, cancellationToken);
        if (location is null)
        {
            return false;
        }

        dbContext.Locations.Remove(location);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
