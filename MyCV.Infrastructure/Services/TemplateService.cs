using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MyCV.Core.DTOs.Templates;
using MyCV.Core.Entities;
using MyCV.Core.Enums;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Persistence;
using MyCV.Shared;

namespace MyCV.Infrastructure.Services;

public class TemplateService : ITemplateService
{
    private readonly ApplicationDbContext _db;
    private readonly ISlugService _slugService;

    public TemplateService(ApplicationDbContext db, ISlugService slugService)
    {
        _db = db;
        _slugService = slugService;
    }

    public async Task<PaginatedResult<Template>> GetTemplatesAsync(int page, int pageSize, string? category, string? sort, CancellationToken cancellationToken = default)
    {
        var query = _db.Templates.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(t => t.Category == category);
        }

        query = sort switch
        {
            "latest" => query.OrderByDescending(t => t.CreatedAt),
            "views" => query.OrderByDescending(t => t.Views),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return PaginatedResult<Template>.Create(items, page, pageSize, total);
    }

    public async Task<Template?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Templates.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Template> CreateAsync(Guid userId, TemplateCreateRequest request, CancellationToken cancellationToken = default)
    {
        var template = new Template
        {
            CreatorId = userId,
            Name = request.Name,
            Slug = await GenerateUniqueSlugAsync(request.Name, cancellationToken),
            Category = request.Category,
            Price = request.Price,
            StructureConfig = JsonDocument.Parse(request.StructureConfig.GetRawText()),
            ThumbnailUrl = request.ThumbnailUrl,
            Status = TemplateStatus.Pending
        };
        _db.Templates.Add(template);
        await _db.SaveChangesAsync(cancellationToken);
        return template;
    }

    public async Task<Template?> UpdateAsync(Guid userId, Guid id, TemplateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var template = await _db.Templates.FirstOrDefaultAsync(t => t.Id == id && t.CreatorId == userId, cancellationToken);
        if (template == null) return null;
        template.Name = request.Name;
        template.Category = request.Category;
        template.Price = request.Price;
        template.StructureConfig = JsonDocument.Parse(request.StructureConfig.GetRawText());
        template.ThumbnailUrl = request.ThumbnailUrl;
        template.Status = TemplateStatus.Pending;
        template.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return template;
    }

    public async Task<Template?> ForkAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var source = await _db.Templates.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (source == null) return null;

        var forked = new Template
        {
            CreatorId = userId,
            Name = $"{source.Name} (Fork)",
            Slug = await GenerateUniqueSlugAsync($"{source.Slug}-fork", cancellationToken),
            Category = source.Category,
            Price = source.Price,
            StructureConfig = JsonDocument.Parse(source.StructureConfig.RootElement.GetRawText()),
            ThumbnailUrl = source.ThumbnailUrl,
            Status = TemplateStatus.Draft
        };

        _db.Templates.Add(forked);
        await _db.SaveChangesAsync(cancellationToken);
        return forked;
    }

    private async Task<string> GenerateUniqueSlugAsync(string name, CancellationToken cancellationToken)
    {
        var baseSlug = _slugService.GenerateSlug(name);
        var slug = baseSlug;
        var counter = 1;

        while (await _db.Templates.AnyAsync(t => t.Slug == slug, cancellationToken))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        return slug;
    }
}

