using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Web.ViewModels.Leagues;

namespace Varify.Web.Controllers;

public class LeaguesController : Controller
{
    private readonly ILeagueService _leagueService;

    public LeaguesController(ILeagueService leagueService)
    {
        _leagueService = leagueService;
    }

    [HttpGet("/leagues")]
    public async Task<IActionResult> Index()
    {
        var result = await _leagueService.GetAllAsync();

        var viewModel = new LeagueListPageViewModel();

        if (!result.Success || result.Data is null)
        {
            return View(viewModel);
        }

        viewModel.Leagues = result.Data
            .Select(x => new LeagueListItemViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Country = x.Country,
                LogoUrl = x.LogoUrl,
                Slug = x.Slug
            })
            .ToList();

        return View(viewModel);
    }
}
