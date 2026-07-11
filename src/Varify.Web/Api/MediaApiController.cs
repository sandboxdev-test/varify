using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;

namespace Varify.Web.Api;

[ApiController]
[Route("api/incidents/{incidentId:int}/media")]
public class MediaApiController : ControllerBase
{
    private readonly IMediaService _mediaService;

    public MediaApiController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetByIncidentId(int incidentId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _mediaService.GetByIncidentIdAsync(incidentId, currentUserId, isAdminOrModerator);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int incidentId, IFormFile file)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var isAdminOrModerator =
            User.IsInRole(RoleNames.Admin) ||
            User.IsInRole(RoleNames.Moderator);

        var result = await _mediaService.UploadIncidentMediaAsync(
            incidentId,
            file,
            userId,
            isAdminOrModerator);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
