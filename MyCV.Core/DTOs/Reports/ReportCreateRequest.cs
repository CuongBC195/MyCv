using MyCV.Core.Enums;

namespace MyCV.Core.DTOs.Reports;

public class ReportCreateRequest
{
    public ReportTargetType TargetType { get; set; }
    public Guid TargetId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }
}

