using Microsoft.EntityFrameworkCore;
using MyCV.Core.DTOs.Reports;
using MyCV.Core.Entities;
using MyCV.Core.Interfaces;
using MyCV.Infrastructure.Persistence;
using MyCV.Shared;

namespace MyCV.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _db;

    public ReportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Report> CreateAsync(Guid reporterId, ReportCreateRequest request, CancellationToken cancellationToken = default)
    {
        var report = new Report
        {
            ReporterId = reporterId,
            TargetType = request.TargetType,
            TargetId = request.TargetId,
            Reason = request.Reason,
            Note = request.Note
        };
        _db.Reports.Add(report);
        await _db.SaveChangesAsync(cancellationToken);
        return report;
    }

    public async Task<PaginatedResult<Report>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _db.Reports.OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return PaginatedResult<Report>.Create(items, page, pageSize, total);
    }

    public async Task<Report?> ResolveAsync(Guid reportId, string note, CancellationToken cancellationToken = default)
    {
        var report = await _db.Reports.FirstOrDefaultAsync(r => r.Id == reportId, cancellationToken);
        if (report == null) return null;
        report.Note = note;
        report.Status = Core.Enums.ReportStatus.Resolved;
        report.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return report;
    }
}

