using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCV.API.Extensions;
using MyCV.Core.DTOs.Templates;
using MyCV.Core.Interfaces;
using MyCV.Shared;

namespace MyCV.API.Controllers;

[ApiController]
[Route("api/templates")]
public class TemplatesController : ControllerBase
{
    private readonly ITemplateService _templateService;

    public TemplatesController(ITemplateService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetTemplates([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? category = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
    {
        var result = await _templateService.GetTemplatesAsync(page, pageSize, category, sort, cancellationToken);
        return ApiResponse<object>.Success(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> GetTemplate(Guid id, CancellationToken cancellationToken)
    {
        var template = await _templateService.GetByIdAsync(id, cancellationToken);
        if (template == null) return NotFound(ApiResponse<object>.Fail("Template not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(template);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] TemplateCreateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var template = await _templateService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetTemplate), new { id = template.Id }, ApiResponse<object>.Success(template, "Created", StatusCodes.Status201Created));
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] TemplateUpdateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var template = await _templateService.UpdateAsync(userId, id, request, cancellationToken);
        if (template == null) return NotFound(ApiResponse<object>.Fail("Template not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(template, "Updated");
    }

    [HttpPost("{id:guid}/fork")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Fork(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var forked = await _templateService.ForkAsync(userId, id, cancellationToken);
        if (forked == null) return NotFound(ApiResponse<object>.Fail("Template not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(forked, "Forked");
    }
}

