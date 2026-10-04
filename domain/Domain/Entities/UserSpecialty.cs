using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class UserSpecialty
{
    public Guid UserId { get; set; }
    public Guid SpecialtyId { get; set; }

    public Specialty Specialty { get; set; } = null!;
}