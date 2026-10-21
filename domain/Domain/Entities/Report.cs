using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities;

public class Report
{
    public Guid Id { get; set; }
    public int TicketNumber { get; set; }
    public Guid ReporterId { get; set; }
    public Guid LocationId { get; set; }
    public Guid ProblemTypeId { get; set; }
    public Guid SpecialtyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public StatusEnum Status { get; set; }
    public PriorityEnum Priority { get; set; } = PriorityEnum.Normal;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public Guid? CancelledBy { get; set; }

    public Location Location { get; set; } = null!;
    public ProblemType ProblemType { get; set; } = null!;
    public Specialty Specialty { get; set; } = null!;

    public ICollection<ReportTechnician> ReportTechnicians { get; set; } = new List<ReportTechnician>();
    public ICollection<ReportHistory> ReportHistories { get; set; } = new List<ReportHistory>();
    public ICollection<ReportPhoto> ReportPhotos { get; set; } = new List<ReportPhoto>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
