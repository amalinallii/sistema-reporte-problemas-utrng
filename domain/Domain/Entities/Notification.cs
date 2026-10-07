using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ReportId { get; set; }
    public string Message { get; set; } = string.Empty;
    public NotificationTypeEnum Type { get; set; }
    public bool Read { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public Report Report { get; set; } = null!;
}