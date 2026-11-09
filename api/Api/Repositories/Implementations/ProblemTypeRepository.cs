using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class ProblemTypeRepository : IProblemTypeRepository
{
    private readonly AppDbContext dbContext;

    public ProblemTypeRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ProblemType>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.ProblemTypes
            .AsNoTracking()
            .Include(problemType => problemType.Specialty)
            .Where(problemType => problemType.Active && problemType.Specialty.Active)
            .OrderBy(problemType => problemType.Specialty.Name)
            .ThenBy(problemType => problemType.Name)
            .ToListAsync(cancellationToken);

    public Task<ProblemType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.ProblemTypes
            .AsNoTracking()
            .Include(problemType => problemType.Specialty)
            .FirstOrDefaultAsync(problemType => problemType.Id == id, cancellationToken);
}
