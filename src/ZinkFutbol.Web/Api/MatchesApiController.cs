using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.DTOs.Matches;
using ZinkFutbol.Domain.Constants;

namespace ZinkFutbol.Web.Api;

[ApiController]
[Route("api/matches")]
public class MatchesApiController : ControllerBase
{
    private readonly IMatchService _matchService;

    public MatchesApiController(IMatchService matchService)
    {
        _matchService = matchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _matchService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _matchService.GetByIdAsync(id);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
    [HttpPost]
    public async Task<IActionResult> Create(MatchCreateDto request)
    {
        var result = await _matchService.CreateAsync(request);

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