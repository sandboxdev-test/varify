using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.DTOs.Matches;
using ZinkFutbol.Domain.Constants;
using ZinkFutbol.Web.ViewModels.Admin;

namespace ZinkFutbol.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class AdminMatchesController : Controller
{
    private readonly IMatchService _matchService;
    private readonly ITeamService _teamService;
    private readonly ISeasonService _seasonService;

    public AdminMatchesController(
        IMatchService matchService,
        ITeamService teamService,
        ISeasonService seasonService)
    {
        _matchService = matchService;
        _teamService = teamService;
        _seasonService = seasonService;
    }

    [HttpGet("/admin/matches/create")]
    public async Task<IActionResult> Create()
    {
        var viewModel = new AdminMatchCreateViewModel();

        await FillSelectListsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("/admin/matches/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminMatchCreateViewModel model)
    {
        if (model.HomeTeamId == model.AwayTeamId)
        {
            ModelState.AddModelError(string.Empty, "Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(model);
            return View(model);
        }

        var result = await _matchService.CreateAsync(new MatchCreateDto
        {
            SeasonId = model.SeasonId,
            HomeTeamId = model.HomeTeamId,
            AwayTeamId = model.AwayTeamId,
            MatchDate = model.MatchDate,
            HomeScore = model.HomeScore,
            AwayScore = model.AwayScore,
            StadiumName = model.StadiumName,
            RefereeName = model.RefereeName,
            VarRefereeName = model.VarRefereeName
        });

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillSelectListsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Maç başarıyla oluşturuldu.";

        return RedirectToAction("Detail", "Matches", new { id = result.Data.Id });
    }

    private async Task FillSelectListsAsync(AdminMatchCreateViewModel model)
    {
        var seasonsResult = await _seasonService.GetAllAsync();

        model.SeasonOptions = seasonsResult.Success && seasonsResult.Data is not null
            ? seasonsResult.Data
                .OrderByDescending(x => x.StartDate)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.LeagueName} - {x.Name}",
                    Selected = x.Id == model.SeasonId
                })
                .ToList()
            : [];

        var teamsResult = await _teamService.GetAllAsync();

        model.TeamOptions = teamsResult.Success && teamsResult.Data is not null
            ? teamsResult.Data
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList()
            : [];

        if (model.SeasonId == 0 && model.SeasonOptions.Any())
        {
            var selectedSeason = model.SeasonOptions.FirstOrDefault();

            if (selectedSeason is not null && int.TryParse(selectedSeason.Value, out var seasonId))
            {
                model.SeasonId = seasonId;
                selectedSeason.Selected = true;
            }
        }
    }

    private void AddErrorsToModelState(List<string> errors, string fallbackMessage)
    {
        if (errors.Any())
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return;
        }

        ModelState.AddModelError(string.Empty, fallbackMessage);
    }
}