using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Incidents;
using Varify.Domain.Constants;

namespace Varify.Web.Api;

[ApiController]
[Route("api/incidents")]
public class IncidentsApiController : ControllerBase
{
    private readonly IMatchIncidentService _incidentService;

    public IncidentsApiController(IMatchIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    [HttpGet("match/{matchId:int}")]
    public async Task<IActionResult> GetApprovedByMatchId(int matchId)
    {
        var result = await _incidentService.GetApprovedByMatchIdAsync(matchId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _incidentService.GetByIdAsync(id, userId, isAdminOrModerator);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(IncidentCreateDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var isAdminOrModerator = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Moderator);

        var result = await _incidentService.CreateAsync(request, userId, isAdminOrModerator);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result);
    }
}
