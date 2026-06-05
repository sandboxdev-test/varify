using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;

namespace ZinkFutbol.Web.Api;

[ApiController]
[Route("api/leagues")]
public class LeaguesApiController : ControllerBase
{
    private readonly ILeagueService _leagueService;

    public LeaguesApiController(ILeagueService leagueService)
    {
        _leagueService = leagueService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _leagueService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _leagueService.GetByIdAsync(id);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}