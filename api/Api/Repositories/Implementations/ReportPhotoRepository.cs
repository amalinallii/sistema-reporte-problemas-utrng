using Api.Data;
using Api.Repositories.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories.Implementations;

public class ReportPhotoRepository : IReportPhotoRepository
{
    private readonly AppDbContext dbContext;

    public ReportPhotoRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ReportPhoto>> GetAllAsync(CancellationToken cancellationToken = default)
        => await dbContext.ReportPhotos
            .AsNoTracking()
            .OrderByDescending(photo => photo.UploadedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ReportPhoto>> GetByReportIdAsync(Guid reportId, CancellationToken cancellationToken = default)
        => await dbContext.ReportPhotos
            .AsNoTracking()
            .Where(photo => photo.ReportId == reportId)
            .OrderByDescending(photo => photo.UploadedAt)
            .ToListAsync(cancellationToken);

    public Task<ReportPhoto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => dbContext.ReportPhotos
            .AsNoTracking()
            .FirstOrDefaultAsync(photo => photo.Id == id, cancellationToken);

    public async Task<Guid> AddAsync(ReportPhoto photo, CancellationToken cancellationToken = default)
    {
        dbContext.ReportPhotos.Add(photo);
        await dbContext.SaveChangesAsync(cancellationToken);
        return photo.Id;
    }

    public async Task UpdateAsync(ReportPhoto photo, CancellationToken cancellationToken = default)
    {
        dbContext.ReportPhotos.Update(photo);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var photo = await dbContext.ReportPhotos.FindAsync(new object[] { id }, cancellationToken);
        if (photo is null)
        {
            return false;
        }

        dbContext.ReportPhotos.Remove(photo);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}