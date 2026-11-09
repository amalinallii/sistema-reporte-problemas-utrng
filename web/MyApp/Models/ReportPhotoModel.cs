namespace MyApp.Models;

public enum ReportPhotoTypeEnum
{
    Evidence = 1,
    Closure = 2
}

public sealed class ReportPhotoModel
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public string Url { get; set; } = string.Empty;
    public ReportPhotoTypeEnum Type { get; set; }
    public DateTime UploadedAt { get; set; }
}
