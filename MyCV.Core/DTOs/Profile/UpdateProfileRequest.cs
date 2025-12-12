namespace MyCV.Core.DTOs.Profile;

public class UpdateProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public Dictionary<string, string?> SocialLinks { get; set; } = new();
}

