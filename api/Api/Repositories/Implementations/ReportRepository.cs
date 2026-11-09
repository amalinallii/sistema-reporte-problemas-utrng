using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext dbContext;

    public ReportRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Report>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Query()
            .OrderByDescending(report => report.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Report>> GetByReporterIdAsync(Guid reporterId, CancellationToken cancellationToken = default)
        => await Query()
            .Where(report => report.ReporterId == reporterId)
            .OrderByDescending(report => report.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Report?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Query().FirstOrDefaultAsync(report => report.Id == id, cancellationToken);

    public async Task<Guid> AddAsync(Report report, CancellationToken cancellationToken = default)
    {
        dbContext.Reports.Add(report);
        await dbContext.SaveChangesAsync(cancellationToken);
        return report.Id;
    }

    private IQueryable<Report> Query()
        => dbContext.Reports
            .AsNoTracking()
            .Include(report => report.Location)
            .Include(report => report.ProblemType)
            .Include(report => report.Specialty)
            .Include(report => report.ReportPhotos);
}
