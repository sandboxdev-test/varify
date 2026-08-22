using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Comments;
using Varify.Domain.Constants;

namespace Varify.Web.Api;

[ApiController]
public class CommentsApiController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsApiController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("api/incidents/{incidentId:int}/comments")]
    public async Task<IActionResult> GetByIncidentId(int incidentId)
    {
        var result = await _commentService.GetByIncidentIdAsync(incidentId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize]
    [EnableRateLimiting("write")]
    [HttpPost("api/incidents/{incidentId:int}/comments")]
    public async Task<IActionResult> Create(
        int incidentId,
        CommentCreateDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _commentService.CreateAsync(
            incidentId,
            request,
            userId,
            isAdminOrModerator);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [Authorize]
    [EnableRateLimiting("write")]
    [HttpPost("api/comments/{commentId:int}/replies")]
    public async Task<IActionResult> Reply(
        int commentId,
        CommentCreateDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _commentService.ReplyAsync(
            commentId,
            request,
            userId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
