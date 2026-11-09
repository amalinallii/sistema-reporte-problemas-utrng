namespace MyApp.Models;

public enum NotificationTypeEnum
{
    StatusChange = 1,
    Reassignment = 2,
    Cancellation = 3,
    Comment = 4
}

public sealed class NotificationModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ReportId { get; set; }
    public string Message { get; set; } = string.Empty;
    public NotificationTypeEnum Type { get; set; }
    public bool Read { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
