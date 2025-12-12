using MyCV.Core.Enums;

namespace MyCV.Core.Entities;

public class Report : BaseEntity
{
    public Guid ReporterId { get; set; }
    public ReportTargetType TargetType { get; set; }
    public Guid TargetId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
}

