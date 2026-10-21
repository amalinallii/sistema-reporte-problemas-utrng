using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities;

public class ProblemType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid SpecialtyId { get; set; }
    public bool Active { get; set; }
    public PriorityEnum DefaultPriority { get; set; } = PriorityEnum.Normal;

    public Specialty Specialty { get; set; } = null!;
}
