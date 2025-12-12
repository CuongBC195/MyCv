using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCV.Core.Interfaces;
using MyCV.Shared;

namespace MyCV.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Constants.RoleAdmin)]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<object>>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetUsersAsync(page, pageSize, search, cancellationToken);
        return ApiResponse<object>.Success(result);
    }

    [HttpPut("users/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<string>>> SetUserStatus(Guid id, [FromQuery] bool isBanned, CancellationToken cancellationToken)
    {
        var updated = await _adminService.SetUserStatusAsync(id, isBanned, cancellationToken);
        if (!updated) return NotFound(ApiResponse<string>.Fail("User not found", StatusCodes.Status404NotFound));
        return ApiResponse<string>.Success("Updated");
    }

    [HttpGet("templates/pending")]
    public async Task<ActionResult<ApiResponse<object>>> PendingTemplates([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetPendingTemplatesAsync(page, pageSize, cancellationToken);
        return ApiResponse<object>.Success(result);
    }

    [HttpPut("templates/{id:guid}/approve")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveTemplate(Guid id, [FromQuery] bool approve = true, CancellationToken cancellationToken = default)
    {
        var template = await _adminService.ApproveTemplateAsync(id, approve, cancellationToken);
        if (template == null) return NotFound(ApiResponse<object>.Fail("Template not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(template, "Updated");
    }

    [HttpDelete("templates/{id:guid}")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteTemplate(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await _adminService.DeleteTemplateAsync(id, cancellationToken);
        if (!deleted) return NotFound(ApiResponse<string>.Fail("Template not found", StatusCodes.Status404NotFound));
        return ApiResponse<string>.Success("Deleted");
    }

    [HttpGet("reports")]
    public async Task<ActionResult<ApiResponse<object>>> Reports([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _adminService.GetReportsAsync(page, pageSize, cancellationToken);
        return ApiResponse<object>.Success(result);
    }

    [HttpPut("reports/{id:guid}/resolve")]
    public async Task<ActionResult<ApiResponse<object>>> ResolveReport(Guid id, [FromBody] ResolveRequest request, CancellationToken cancellationToken = default)
    {
        var report = await _adminService.ResolveReportAsync(id, request.Note, cancellationToken);
        if (report == null) return NotFound(ApiResponse<object>.Fail("Report not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(report, "Resolved");
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<object>>> Stats(CancellationToken cancellationToken = default)
    {
        var stats = await _adminService.GetStatsAsync(cancellationToken);
        return ApiResponse<object>.Success(stats);
    }

    public class ResolveRequest
    {
        public string Note { get; set; } = string.Empty;
    }
}

