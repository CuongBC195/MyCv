using MyCV.Core.DTOs.Resumes;
using MyCV.Core.Entities;
using MyCV.Shared;

namespace MyCV.Core.Interfaces;

public interface IResumeService
{
    Task<PaginatedResult<Resume>> GetResumesAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Resume?> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
    Task<Resume> CreateAsync(Guid userId, ResumeCreateRequest request, CancellationToken cancellationToken = default);
    Task<Resume?> UpdateAsync(Guid userId, Guid resumeId, ResumeUpdateRequest request, CancellationToken cancellationToken = default);
    Task<Resume?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task IncrementViewAsync(Guid resumeId, CancellationToken cancellationToken = default);
}

