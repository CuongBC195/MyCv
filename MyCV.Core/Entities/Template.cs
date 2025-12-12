using System.Text.Json;
using MyCV.Core.Enums;

namespace MyCV.Core.Entities;

public class Template : BaseEntity
{
    public Guid? CreatorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public JsonDocument StructureConfig { get; set; } = JsonDocument.Parse("{}");
    public string? ThumbnailUrl { get; set; }
    public TemplateStatus Status { get; set; } = TemplateStatus.Pending;
    public int Views { get; set; }
}

