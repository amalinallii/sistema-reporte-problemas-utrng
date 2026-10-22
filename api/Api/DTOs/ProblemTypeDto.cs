using Domain.Enums;

namespace Api.DTOs;

public sealed class ProblemTypeDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    public Guid SpecialtyId { get; init; }

    public string SpecialtyName { get; init; } = string.Empty;

    public PriorityEnum DefaultPriority { get; init; }
}
