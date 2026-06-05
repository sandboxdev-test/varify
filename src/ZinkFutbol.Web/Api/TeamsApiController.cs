using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;

namespace ZinkFutbol.Web.Api;

[ApiController]
[Route("api/teams")]
public class TeamsApiController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsApiController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _teamService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _teamService.GetByIdAsync(id);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}