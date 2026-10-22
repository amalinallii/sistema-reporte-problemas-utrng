using Api.DTOs;

namespace Api.Services.Contracts;

public interface IProblemTypeService
{
    Task<IReadOnlyList<ProblemTypeDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
