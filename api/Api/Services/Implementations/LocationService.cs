using Api.Common.Errors;
using Api.Common.Pagination;
using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;

namespace Api.Services.Implementations;

public class LocationService : ILocationService
{
    private readonly ILocationRepository repository;
    private readonly LocationMapper mapper;

    public LocationService(ILocationRepository repository, LocationMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<LocationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var locations = await repository.GetAllAsync(cancellationToken);

        return locations.Select(mapper.ToDto).ToList();
    }

    public async Task<PagedResult<LocationDto>> GetPagedAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var paged = await repository.GetPagedAsync(request, cancellationToken);

        return PagedResult<LocationDto>.Create(
            paged.Items.Select(mapper.ToDto).ToList(),
            paged.Page,
            paged.PageSize,
            paged.TotalCount);
    }

    public async Task<LocationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var location = await repository.GetByIdAsync(id, cancellationToken);

        return location is null ? null : mapper.ToDto(location);
    }

    public async Task<LocationDto> CreateAsync(CreateLocationRequest request, CancellationToken cancellationToken = default)
    {
        var location = mapper.ToEntity(request);
        location.Id = Guid.NewGuid();
        location.CreatedAt = DateTime.UtcNow;

        await repository.AddAsync(location, cancellationToken);

        return mapper.ToDto(location);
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