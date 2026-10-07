using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities;

public class ReportHistory
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public Guid UserId { get; set; }
    public ActionTypeEnum ActionType { get; set; }
    public StatusEnum? PreviousStatus { get; set; }
    public StatusEnum? NewStatus { get; set; }
    public Guid? PreviousTechnicianId { get; set; }
    public Guid? NewTechnicianId { get; set; }
    public string? CommentText { get; set; }
    public DateTime ChangedAt { get; set; }

    public Report Report { get; set; } = null!;
}