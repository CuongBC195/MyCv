using MyCV.Core.DTOs.Profile;
using MyCV.Core.Entities;

namespace MyCV.Core.Interfaces;

public interface IProfileService
{
    Task<ProfileResponse> GetMeAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProfileResponse> UpdateMeAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProfileSection>> GetSectionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProfileSection> CreateSectionAsync(Guid userId, ProfileSectionCreateRequest request, CancellationToken cancellationToken = default);
    Task<ProfileSection?> UpdateSectionAsync(Guid userId, Guid sectionId, ProfileSectionUpdateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteSectionAsync(Guid userId, Guid sectionId, CancellationToken cancellationToken = default);
}

