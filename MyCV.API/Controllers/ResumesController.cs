using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyCV.API.Extensions;
using MyCV.Core.DTOs.Resumes;
using MyCV.Core.Interfaces;
using MyCV.Shared;
using MyCV.Shared.Options;

namespace MyCV.API.Controllers;

[ApiController]
[Route("api/resumes")]
public class ResumesController : ControllerBase
{
    private readonly IResumeService _resumeService;
    private readonly IPdfService _pdfService;
    private readonly PdfSettings _pdfSettings;

    public ResumesController(IResumeService resumeService, IPdfService pdfService, IOptions<PdfSettings> pdfOptions)
    {
        _resumeService = resumeService;
        _pdfService = pdfService;
        _pdfSettings = pdfOptions.Value;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> GetResumes([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var userId = User.GetUserId();
        var result = await _resumeService.GetResumesAsync(userId, page, pageSize, cancellationToken);
        return ApiResponse<object>.Success(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] ResumeCreateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var resume = await _resumeService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = resume.Id }, ApiResponse<object>.Success(resume, "Created", StatusCodes.Status201Created));
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var resume = await _resumeService.GetByIdAsync(userId, id, cancellationToken);
        if (resume == null) return NotFound(ApiResponse<object>.Fail("Resume not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(resume);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] ResumeUpdateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var resume = await _resumeService.UpdateAsync(userId, id, request, cancellationToken);
        if (resume == null) return NotFound(ApiResponse<object>.Fail("Resume not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(resume, "Updated");
    }

    [HttpGet("{slug}/view")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> ViewBySlug(string slug, CancellationToken cancellationToken)
    {
        var resume = await _resumeService.GetPublicBySlugAsync(slug, cancellationToken);
        if (resume == null) return NotFound(ApiResponse<object>.Fail("Resume not found", StatusCodes.Status404NotFound));
        _ = Task.Run(() => _resumeService.IncrementViewAsync(resume.Id, cancellationToken));
        return ApiResponse<object>.Success(resume);
    }

    [HttpPost("{id:guid}/export-pdf")]
    [Authorize]
    public async Task<IActionResult> ExportPdf(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var resume = await _resumeService.GetByIdAsync(userId, id, cancellationToken);
        if (resume == null) return NotFound(ApiResponse<object>.Fail("Resume not found", StatusCodes.Status404NotFound));

        var viewUrl = $"{_pdfSettings.BaseViewUrl.TrimEnd('/')}/{resume.Slug}/view";
        var pdfBytes = await _pdfService.GenerateFromUrlAsync(viewUrl, cancellationToken);
        return File(pdfBytes, "application/pdf", $"{resume.Slug}.pdf");
    }
}

