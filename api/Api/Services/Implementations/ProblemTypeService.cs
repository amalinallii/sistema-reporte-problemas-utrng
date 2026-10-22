using Api.DTOs;
using Api.Mappings;
using Api.Repositories.Contracts;
using Api.Services.Contracts;

namespace Api.Services.Implementations;

public class ProblemTypeService : IProblemTypeService
{
    private readonly IProblemTypeRepository repository;
    private readonly ProblemTypeMapper mapper;

    public ProblemTypeService(IProblemTypeRepository repository, ProblemTypeMapper mapper)
    {
        this.repository = repository;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<ProblemTypeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var problemTypes = await repository.GetAllAsync(cancellationToken);

        return problemTypes.Select(mapper.ToDto).ToList();
    }
}
