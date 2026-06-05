using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.DTOs.Incidents;

namespace ZinkFutbol.Web.Api;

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

        var result = await _incidentService.GetByIdAsync(id, userId);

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

        var result = await _incidentService.CreateAsync(request, userId);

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