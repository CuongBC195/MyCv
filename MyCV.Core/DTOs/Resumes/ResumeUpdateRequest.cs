using System.Text.Json;

namespace MyCV.Core.DTOs.Resumes;

public class ResumeUpdateRequest
{
    public string Title { get; set; } = string.Empty;
    public JsonElement DataSnapshot { get; set; }
    public bool IsPublic { get; set; }
}

