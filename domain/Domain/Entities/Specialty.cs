using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Specialty
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; }

    public ICollection<ProblemType> ProblemTypes { get; set; } = new List<ProblemType>();
    public ICollection<UserSpecialty> UserSpecialties { get; set; } = new List<UserSpecialty>();
}