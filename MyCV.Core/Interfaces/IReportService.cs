using MyCV.Core.DTOs.Reports;
using MyCV.Core.Entities;
using MyCV.Shared;

namespace MyCV.Core.Interfaces;

public interface IReportService
{
    Task<Report> CreateAsync(Guid reporterId, ReportCreateRequest request, CancellationToken cancellationToken = default);
    Task<PaginatedResult<Report>> GetReportsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<Report?> ResolveAsync(Guid reportId, string note, CancellationToken cancellationToken = default);
}

