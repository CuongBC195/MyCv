using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyCV.Core.Entities;
using MyCV.Core.Enums;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Entities;
using MyCV.Infrastructure.Persistence;
using MyCV.Shared;

namespace MyCV.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<PaginatedResult<ApplicationUserSummary>> GetUsersAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        var query = _userManager.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => (u.Email ?? "").Contains(search) || (u.FullName ?? "").Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var users = await query.OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = users.Select(u => new ApplicationUserSummary
        {
            Id = u.Id,
            Email = u.Email ?? string.Empty,
            FullName = u.FullName,
            IsBanned = u.IsBanned,
            CreatedAt = u.CreatedAt
        }).ToList();

        return PaginatedResult<ApplicationUserSummary>.Create(items, page, pageSize, total);
    }

    public async Task<bool> SetUserStatusAsync(Guid userId, bool isBanned, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null) return false;
        user.IsBanned = isBanned;
        await _userManager.UpdateAsync(user);
        return true;
    }

    public async Task<PaginatedResult<Template>> GetPendingTemplatesAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Templates.Where(t => t.Status == TemplateStatus.Pending)
            .OrderByDescending(t => t.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return PaginatedResult<Template>.Create(items, page, pageSize, total);
    }

    public async Task<Template?> ApproveTemplateAsync(Guid templateId, bool approve, CancellationToken cancellationToken = default)
    {
        var template = await _db.Templates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template == null) return null;
        template.Status = approve ? TemplateStatus.Published : TemplateStatus.Rejected;
        template.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return template;
    }

    public async Task<bool> DeleteTemplateAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        var template = await _db.Templates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template == null) return false;
        _db.Templates.Remove(template);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<PaginatedResult<Report>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Reports.OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return PaginatedResult<Report>.Create(items, page, pageSize, total);
    }

    public async Task<Report?> ResolveReportAsync(Guid reportId, string note, CancellationToken cancellationToken = default)
    {
        var report = await _db.Reports.FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken);
        if (report == null) return null;
        report.Note = note;
        report.Status = ReportStatus.Resolved;
        report.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return report;
    }

    public async Task<StatsResponse> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _userManager.Users.CountAsync(cancellationToken);
        var totalResumes = await _db.Resumes.CountAsync(cancellationToken);
        var today = DateTime.UtcNow.Date;
        var todayViews = await _db.Resumes.Where(r => r.UpdatedAt >= today || r.CreatedAt >= today)
            .SumAsync(r => r.ViewCount, cancellationToken);
        return new StatsResponse
        {
            TotalUsers = totalUsers,
            TotalResumes = totalResumes,
            TodayViews = todayViews
        };
    }
}

