using System.Text.Json;
using MyCV.Core.Enums;

namespace MyCV.Core.DTOs.Profile;

public class ProfileSectionUpdateRequest
{
    public ProfileSectionType Type { get; set; }
    public JsonElement Content { get; set; }
    public int OrderIndex { get; set; }
}

