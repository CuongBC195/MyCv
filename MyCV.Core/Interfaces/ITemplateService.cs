using MyCV.Core.DTOs.Templates;
using MyCV.Core.Entities;
using MyCV.Shared;

namespace MyCV.Core.Interfaces;

public interface ITemplateService
{
    Task<PaginatedResult<Template>> GetTemplatesAsync(int page, int pageSize, string? category, string? sort, CancellationToken cancellationToken = default);
    Task<Template?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Template> CreateAsync(Guid userId, TemplateCreateRequest request, CancellationToken cancellationToken = default);
    Task<Template?> UpdateAsync(Guid userId, Guid id, TemplateUpdateRequest request, CancellationToken cancellationToken = default);
    Task<Template?> ForkAsync(Guid userId, Guid id, CancellationToken cancellationToken = default);
}

