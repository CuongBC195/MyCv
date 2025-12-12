using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCV.API.Extensions;
using MyCV.Core.DTOs.Reports;
using MyCV.Core.Interfaces;
using MyCV.Shared;

namespace MyCV.API.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] ReportCreateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var report = await _reportService.CreateAsync(userId, request, cancellationToken);
        return ApiResponse<object>.Success(report, "Reported", StatusCodes.Status201Created);
    }
}

