using Api.Common.Pagination;
using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class SpecialtyRepository : ISpecialtyRepository
{
    private readonly AppDbContext dbContext;

    public SpecialtyRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Specialty>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.Specialties
            .AsNoTracking()
            .OrderBy(specialty => specialty.Name)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Specialty>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        => await dbContext.Specialties
            .AsNoTracking()
            .OrderBy(specialty => specialty.Name)
            .ToPagedResultAsync(request, cancellationToken);

    public Task<Specialty?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.Specialties
            .AsNoTracking()
            .FirstOrDefaultAsync(specialty => specialty.Id == id, cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return await dbContext.Specialties
            .AsNoTracking()
            .AnyAsync(specialty =>
                specialty.Name.ToLower() == normalized
                && (excludingId == null || specialty.Id != excludingId.Value),
                cancellationToken);
    }

    public async Task<Guid> AddAsync(Specialty specialty, CancellationToken cancellationToken = default)
    {
        dbContext.Specialties.Add(specialty);
        await dbContext.SaveChangesAsync(cancellationToken);
        return specialty.Id;
    }

    public async Task UpdateAsync(Specialty specialty, CancellationToken cancellationToken = default)
    {
        dbContext.Specialties.Update(specialty);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var specialty = await dbContext.Specialties.FindAsync(new object[] { id }, cancellationToken);
        if (specialty is null)
        {
            return false;
        }

        dbContext.Specialties.Remove(specialty);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}