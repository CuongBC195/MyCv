using System.Text.Json;
using MyCV.Core.Enums;

namespace MyCV.Core.Entities;

public class ProfileSection : BaseEntity
{
    public Guid UserId { get; set; }
    public ProfileSectionType Type { get; set; }
    public JsonDocument Content { get; set; } = JsonDocument.Parse("{}");
    public int OrderIndex { get; set; }
}

