using System.Text.Json;

namespace MyCV.Core.Entities;

public class Resume : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid TemplateId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public JsonDocument DataSnapshot { get; set; } = JsonDocument.Parse("{}");
    public bool IsPublic { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
}

