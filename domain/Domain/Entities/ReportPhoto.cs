using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;

namespace Domain.Entities;

public class ReportPhoto
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public string Url { get; set; } = string.Empty;
    public ReportPhotoTypeEnum Type { get; set; }
    public DateTime UploadedAt { get; set; }

    public Report Report { get; set; } = null!;
}