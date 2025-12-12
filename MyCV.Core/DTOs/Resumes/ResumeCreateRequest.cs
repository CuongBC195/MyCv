namespace MyCV.Core.DTOs.Resumes;

public class ResumeCreateRequest
{
    public Guid TemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<Guid> ProfileSectionIds { get; set; } = new();
    public bool IsPublic { get; set; }
}

