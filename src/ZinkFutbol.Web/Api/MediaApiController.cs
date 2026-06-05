using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Domain.Constants;

namespace ZinkFutbol.Web.Api;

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
        var result = await _mediaService.GetByIncidentIdAsync(incidentId);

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