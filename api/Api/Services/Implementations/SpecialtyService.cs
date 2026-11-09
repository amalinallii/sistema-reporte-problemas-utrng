using Api.Common.Errors;
using Api.Common.Pagination;
using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;
using Domain.Entities;

namespace Api.Services.Implementations;

public class SpecialtyService : ISpecialtyService
{
    private readonly ISpecialtyRepository repository;
    private readonly SpecialtyMapper mapper;

    public SpecialtyService(ISpecialtyRepository repository, SpecialtyMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SpecialtyDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var specialties = await repository.GetAllAsync(cancellationToken);
        return specialties.Select(mapper.ToDto).ToList();
    }

    public async Task<PagedResult<SpecialtyDto>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var paged = await repository.GetPagedAsync(request, cancellationToken);
        return PagedResult<SpecialtyDto>.Create(
            paged.Items.Select(mapper.ToDto).ToList(),
            paged.Page,
            paged.PageSize,
            paged.TotalCount);
    }

    public async Task<SpecialtyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var specialty = await repository.GetByIdAsync(id, cancellationToken);
        return specialty is null ? null : mapper.ToDto(specialty);
    }

    public async Task<SpecialtyDto> CreateAsync(CreateSpecialtyRequest request, CancellationToken cancellationToken = default)
    {
        if (await repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw ApiException.Conflict("Ya existe una especialidad con ese nombre.");
        }

        var specialty = mapper.ToEntity(request);
        specialty.Id = Guid.NewGuid();

        await repository.AddAsync(specialty, cancellationToken);
        return mapper.ToDto(specialty);
    }

    public async Task<SpecialtyDto> UpdateAsync(Guid id, UpdateSpecialtyRequest request, CancellationToken cancellationToken = default)
    {
        var specialty = await repository.GetByIdAsync(id, cancellationToken);
        if (specialty is null)
        {
            throw ApiException.NotFound();
        }

        if (await repository.ExistsByNameAsync(request.Name, id, cancellationToken))
        {
            throw ApiException.Conflict("Ya existe una especialidad con ese nombre.");
        }

        mapper.Update(request, specialty);
        await repository.UpdateAsync(specialty, cancellationToken);
        return mapper.ToDto(specialty);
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