using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Scout;

namespace Varify.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class ScoutController : Controller
{
    private readonly IScoutService _scoutService;

    public ScoutController(IScoutService scoutService)
    {
        _scoutService = scoutService;
    }

    [HttpGet("/scout")]
    public IActionResult Index()
    {
        return View(new ScoutIndexViewModel());
    }

    [HttpPost("/scout/search")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(string playerName, string mode, CancellationToken cancellationToken)
    {
        var result = await _scoutService.SearchSimilarPlayersAsync(playerName, mode, cancellationToken);

        var viewModel = new ScoutIndexViewModel
        {
            PlayerNameQuery = playerName,
            Mode = mode == "all" ? "all" : "merged"
        };

        if (!result.Success || result.Data is null)
        {
            viewModel.ErrorMessage = result.Message;
        }
        else
        {
            viewModel.TargetName = result.Data.TargetName;
            viewModel.TargetPosition = result.Data.TargetPosition;
            viewModel.SimilarPlayers = result.Data.SimilarPlayers;
        }

        return View(nameof(Index), viewModel);
    }
}
