using System.Text.Json;

namespace MyCV.Core.DTOs.Templates;

public class TemplateCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public JsonElement StructureConfig { get; set; }
    public string? ThumbnailUrl { get; set; }
}

