using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MyCV.Core.DTOs.Resumes;
using MyCV.Core.Entities;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Persistence;
using MyCV.Shared;

namespace MyCV.Infrastructure.Services;

public class ResumeService : IResumeService
{
    private readonly ApplicationDbContext _db;
    private readonly ISlugService _slugService;

    public ResumeService(ApplicationDbContext db, ISlugService slugService)
    {
        _db = db;
        _slugService = slugService;
    }

    public async Task<PaginatedResult<Resume>> GetResumesAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Resumes.Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return PaginatedResult<Resume>.Create(items, page, pageSize, total);
    }

    public Task<Resume?> GetByIdAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        return _db.Resumes.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, cancellationToken);
    }

    public async Task<Resume> CreateAsync(Guid userId, ResumeCreateRequest request, CancellationToken cancellationToken = default)
    {
        var template = await _db.Templates.FirstAsync(t => t.Id == request.TemplateId, cancellationToken);
        var sections = await _db.ProfileSections
            .Where(s => s.UserId == userId && request.ProfileSectionIds.Contains(s.Id))
            .ToListAsync(cancellationToken);

        var snapshotPayload = new
        {
            template = new
            {
                template.Id,
                template.Name,
                template.Slug,
                config = template.StructureConfig.RootElement.Clone()
            },
            sections = sections.Select(s => new
            {
                s.Id,
                s.Type,
                content = s.Content.RootElement.Clone(),
                s.OrderIndex
            })
        };

        var snapshotJson = JsonSerializer.Serialize(snapshotPayload);

        var resume = new Resume
        {
            UserId = userId,
            TemplateId = template.Id,
            Title = request.Title,
            Slug = await GenerateUniqueSlugAsync(request.Title, cancellationToken),
            DataSnapshot = JsonDocument.Parse(snapshotJson),
            IsPublic = request.IsPublic,
            PublishedAt = request.IsPublic ? DateTime.UtcNow : null
        };

        _db.Resumes.Add(resume);
        await _db.SaveChangesAsync(cancellationToken);
        return resume;
    }

    public async Task<Resume?> UpdateAsync(Guid userId, Guid resumeId, ResumeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var resume = await _db.Resumes.FirstOrDefaultAsync(r => r.Id == resumeId && r.UserId == userId, cancellationToken);
        if (resume == null) return null;
        resume.Title = request.Title;
        resume.DataSnapshot = JsonDocument.Parse(request.DataSnapshot.GetRawText());
        resume.IsPublic = request.IsPublic;
        resume.PublishedAt = request.IsPublic ? resume.PublishedAt ?? DateTime.UtcNow : null;
        resume.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return resume;
    }

    public Task<Resume?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return _db.Resumes.FirstOrDefaultAsync(r => r.Slug == slug && r.IsPublic, cancellationToken);
    }

    public async Task IncrementViewAsync(Guid resumeId, CancellationToken cancellationToken = default)
    {
        var resume = await _db.Resumes.FirstOrDefaultAsync(r => r.Id == resumeId, cancellationToken);
        if (resume == null) return;
        resume.ViewCount += 1;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> GenerateUniqueSlugAsync(string title, CancellationToken cancellationToken)
    {
        var baseSlug = _slugService.GenerateSlug(title);
        var slug = baseSlug;
        var counter = 1;
        while (await _db.Resumes.AnyAsync(r => r.Slug == slug, cancellationToken))
        {
            slug = $"{baseSlug}-{counter++}";
        }
        return slug;
    }
}

