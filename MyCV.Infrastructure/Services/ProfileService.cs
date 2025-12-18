using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyCV.Core.DTOs.Profile;
using MyCV.Core.Entities;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Entities;
using MyCV.Infrastructure.Persistence;

namespace MyCV.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<ProfileResponse?> GetMeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user == null ? null : Map(user);
    }

    public async Task<ProfileResponse?> UpdateMeAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return null;
        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.AvatarUrl = request.AvatarUrl;
        user.Bio = request.Bio;
        user.SocialLinks = request.SocialLinks;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return Map(user);
    }

    public async Task<IEnumerable<ProfileSection>> GetSectionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.ProfileSections
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.OrderIndex)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProfileSection> CreateSectionAsync(Guid userId, ProfileSectionCreateRequest request, CancellationToken cancellationToken = default)
    {
        var section = new ProfileSection
        {
            UserId = userId,
            Type = request.Type,
            Content = JsonDocument.Parse(request.Content.GetRawText()),
            OrderIndex = request.OrderIndex
        };
        _db.ProfileSections.Add(section);
        await _db.SaveChangesAsync(cancellationToken);
        return section;
    }

    public async Task<ProfileSection?> UpdateSectionAsync(Guid userId, Guid sectionId, ProfileSectionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var section = await _db.ProfileSections.FirstOrDefaultAsync(s => s.Id == sectionId && s.UserId == userId, cancellationToken);
        if (section == null) return null;
        section.Type = request.Type;
        section.Content = JsonDocument.Parse(request.Content.GetRawText());
        section.OrderIndex = request.OrderIndex;
        section.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return section;
    }

    public async Task<bool> DeleteSectionAsync(Guid userId, Guid sectionId, CancellationToken cancellationToken = default)
    {
        var section = await _db.ProfileSections.FirstOrDefaultAsync(s => s.Id == sectionId && s.UserId == userId, cancellationToken);
        if (section == null) return false;
        _db.ProfileSections.Remove(section);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ProfileResponse Map(ApplicationUser user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        FullName = user.FullName,
        Phone = user.Phone,
        AvatarUrl = user.AvatarUrl,
        Bio = user.Bio,
        SocialLinks = user.SocialLinks
    };
}

