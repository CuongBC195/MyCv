using MyCV.Core.Entities;
using MyCV.Shared;

namespace MyCV.Core.Interfaces;

public interface IAdminService
{
    Task<PaginatedResult<ApplicationUserSummary>> GetUsersAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<bool> SetUserStatusAsync(Guid userId, bool isBanned, CancellationToken cancellationToken = default);
    Task<PaginatedResult<Template>> GetPendingTemplatesAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Template?> ApproveTemplateAsync(Guid templateId, bool approve, CancellationToken cancellationToken = default);
    Task<bool> DeleteTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);
    Task<PaginatedResult<Report>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Report?> ResolveReportAsync(Guid reportId, string note, CancellationToken cancellationToken = default);
    Task<StatsResponse> GetStatsAsync(CancellationToken cancellationToken = default);
}

public class ApplicationUserSummary
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsBanned { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StatsResponse
{
    public int TotalUsers { get; set; }
    public int TotalResumes { get; set; }
    public int TodayViews { get; set; }
}

