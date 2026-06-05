using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Web.ViewModels.Teams;

namespace ZinkFutbol.Web.Controllers;

public class TeamsController : Controller
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpGet("/teams")]
    public async Task<IActionResult> Index()
    {
        var result = await _teamService.GetAllAsync();

        var viewModel = new TeamListPageViewModel();

        if (!result.Success || result.Data is null)
        {
            return View(viewModel);
        }

        viewModel.Teams = result.Data
            .Select(x => new TeamListItemViewModel
            {
                Id = x.Id,
                Name = x.Name,
                ShortName = x.ShortName,
                LogoUrl = x.LogoUrl,
                PrimaryColor = x.PrimaryColor,
                SecondaryColor = x.SecondaryColor,
                Slug = x.Slug
            })
            .ToList();

        return View(viewModel);
    }
}