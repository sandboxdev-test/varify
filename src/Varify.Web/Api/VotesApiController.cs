using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Votes;

namespace Varify.Web.Api;

[ApiController]
[Route("api/incidents/{incidentId:int}/votes")]
public class VotesApiController : ControllerBase
{
    private readonly IVoteService _voteService;

    public VotesApiController(IVoteService voteService)
    {
        _voteService = voteService;
    }

    [Authorize]
    [EnableRateLimiting("write")]
    [HttpPost]
    public async Task<IActionResult> Vote(int incidentId, VoteCreateDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _voteService.VoteAsync(incidentId, request, userId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(int incidentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var result = await _voteService.GetSummaryAsync(incidentId, userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
