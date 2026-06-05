using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;

namespace ZinkFutbol.Web.Api;

[ApiController]
[Route("api/seasons")]
public class SeasonsApiController : ControllerBase
{
    private readonly ISeasonService _seasonService;

    public SeasonsApiController(ISeasonService seasonService)
    {
        _seasonService = seasonService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _seasonService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _seasonService.GetActiveSeasonAsync();

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}