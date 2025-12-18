using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCV.API.Extensions;
using MyCV.Core.DTOs.Profile;
using MyCV.Core.Interfaces;
using MyCV.Shared;

namespace MyCV.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponse>>> GetMe(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var profile = await _profileService.GetMeAsync(userId, cancellationToken);
        if (profile == null) return Unauthorized(ApiResponse<ProfileResponse>.Fail("Unauthorized", StatusCodes.Status401Unauthorized));
        return ApiResponse<ProfileResponse>.Success(profile);
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponse>>> UpdateMe([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var profile = await _profileService.UpdateMeAsync(userId, request, cancellationToken);
        if (profile == null) return Unauthorized(ApiResponse<ProfileResponse>.Fail("Unauthorized", StatusCodes.Status401Unauthorized));
        return ApiResponse<ProfileResponse>.Success(profile);
    }

    [HttpGet("sections")]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetSections(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var sections = await _profileService.GetSectionsAsync(userId, cancellationToken);
        return ApiResponse<IEnumerable<object>>.Success(sections);
    }

    [HttpPost("sections")]
    public async Task<ActionResult<ApiResponse<object>>> CreateSection([FromBody] ProfileSectionCreateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var section = await _profileService.CreateSectionAsync(userId, request, cancellationToken);
        return ApiResponse<object>.Success(section, "Created");
    }

    [HttpPut("sections/{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSection(Guid id, [FromBody] ProfileSectionUpdateRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var section = await _profileService.UpdateSectionAsync(userId, id, request, cancellationToken);
        if (section == null) return NotFound(ApiResponse<object>.Fail("Section not found", StatusCodes.Status404NotFound));
        return ApiResponse<object>.Success(section, "Updated");
    }

    [HttpDelete("sections/{id:guid}")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteSection(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var deleted = await _profileService.DeleteSectionAsync(userId, id, cancellationToken);
        if (!deleted) return NotFound(ApiResponse<string>.Fail("Section not found", StatusCodes.Status404NotFound));
        return ApiResponse<string>.Success("Deleted");
    }
}

