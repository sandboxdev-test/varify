using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;

namespace Varify.Web.Controllers;

public class MediaFilesController : Controller
{
    private readonly IMediaService _mediaService;

    public MediaFilesController(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    [HttpGet("/media/{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var isAdminOrModerator =
            User.IsInRole(RoleNames.Admin) ||
            User.IsInRole(RoleNames.Moderator);

        var result = await _mediaService.GetFileStreamAsync(id, userId, isAdminOrModerator);

        if (!result.Success || result.Data is null)
        {
            return NotFound();
        }

        Response.Headers.CacheControl = "public, max-age=86400";

        return File(result.Data.Stream, result.Data.ContentType, result.Data.FileName);
    }
}
