using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class ReportTechnician
{
    public Guid ReportId { get; set; }
    public Guid UserId { get; set; }
    public DateTime AssignedAt { get; set; }

    public Report Report { get; set; } = null!;
}