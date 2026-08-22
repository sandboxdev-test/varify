using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Matches;
using Varify.Domain.Constants;
using Varify.Domain.Enums;
using Varify.Web.ViewModels.Admin;
using Varify.Web.ViewModels.Shared;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminMatchesController : Controller
{
    private readonly IMatchService _matchService;
    private readonly ITeamService _teamService;
    private readonly ISeasonService _seasonService;
    private readonly IMatchOfficialService _matchOfficialService;

    public AdminMatchesController(
        IMatchService matchService,
        ITeamService teamService,
        ISeasonService seasonService,
        IMatchOfficialService matchOfficialService)
    {
        _matchService = matchService;
        _teamService = teamService;
        _seasonService = seasonService;
        _matchOfficialService = matchOfficialService;
    }

    [HttpGet("/admin/matches")]
    public async Task<IActionResult> Index(
        [FromQuery] bool includeDeleted = false,
        [FromQuery] int? teamId = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1)
    {
        const int pageSize = 20;

        var result = await _matchService.GetAllForAdminAsync(includeDeleted, teamId, search, page, pageSize);

        var viewModel = new AdminMatchListViewModel
        {
            IncludeDeleted = includeDeleted,
            TeamId = teamId,
            Search = search
        };

        var teamsResult = await _teamService.GetAllAsync();

        viewModel.TeamOptions = teamsResult.Success && teamsResult.Data is not null
            ? teamsResult.Data
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name,
                    Selected = x.Id == teamId
                })
                .ToList()
            : [];

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Matches = result.Data.Items
            .Select(x => new AdminMatchListItemViewModel
            {
                Id = x.Id,
                LeagueName = x.LeagueName,
                SeasonName = x.SeasonName,
                HomeTeamName = x.HomeTeamName,
                HomeTeamLogoUrl = x.HomeTeamLogoUrl,
                AwayTeamName = x.AwayTeamName,
                AwayTeamLogoUrl = x.AwayTeamLogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status,
                Visibility = x.Visibility,
                IsDeleted = x.IsDeleted,
                DeletedAt = x.DeletedAt
            })
            .ToList();

        var routeValues = new Dictionary<string, string?>
        {
            ["includeDeleted"] = includeDeleted ? "true" : null,
            ["teamId"] = teamId?.ToString(),
            ["search"] = search
        };

        viewModel.Pagination = new PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Index),
            ControllerName = "AdminMatches",
            RouteValues = routeValues
        };

        return View(viewModel);
    }

    [HttpPost("/admin/matches/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _matchService.DeleteAsync(id, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/matches/{id:int}/permanent-delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PermanentDelete(int id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _matchService.PermanentlyDeleteAsync(id, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index), new { includeDeleted = true });
    }

    [HttpPost("/admin/matches/{id:int}/restore")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _matchService.RestoreAsync(id, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index), new { includeDeleted = true });
    }

    [HttpPost("/admin/matches/{id:int}/visibility")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetVisibility(int id, [FromForm] MatchVisibility visibility)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _matchService.SetVisibilityAsync(id, visibility, actorUserId);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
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
            VarRefereeName = model.VarRefereeName,
            AssistantReferee1Name = model.AssistantReferee1Name,
            AssistantReferee2Name = model.AssistantReferee2Name,
            FourthOfficialName = model.FourthOfficialName,
            AvarRefereeName = model.AvarRefereeName,
            ObserverName = model.ObserverName,
            Delegate1Name = model.Delegate1Name,
            Delegate2Name = model.Delegate2Name,
            Delegate3Name = model.Delegate3Name,
            Delegate4Name = model.Delegate4Name,
            Visibility = model.Visibility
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

    [HttpGet("/admin/matches/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _matchService.GetByIdAsync(id, canViewRestricted: true);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        var match = result.Data;

        var viewModel = new AdminMatchEditViewModel
        {
            Id = match.Id,
            SeasonId = match.SeasonId,
            HomeTeamId = match.HomeTeamId,
            AwayTeamId = match.AwayTeamId,
            MatchDate = match.MatchDate,
            HomeScore = match.HomeScore,
            AwayScore = match.AwayScore,
            StadiumName = match.StadiumName,
            RefereeName = match.RefereeName,
            VarRefereeName = match.VarRefereeName,
            AssistantReferee1Name = match.AssistantReferee1Name,
            AssistantReferee2Name = match.AssistantReferee2Name,
            FourthOfficialName = match.FourthOfficialName,
            AvarRefereeName = match.AvarRefereeName,
            ObserverName = match.ObserverName,
            Delegate1Name = match.Delegate1Name,
            Delegate2Name = match.Delegate2Name,
            Delegate3Name = match.Delegate3Name,
            Delegate4Name = match.Delegate4Name,
            Visibility = Enum.Parse<MatchVisibility>(match.Visibility)
        };

        await FillSelectListsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("/admin/matches/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromForm] AdminMatchEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (model.HomeTeamId == model.AwayTeamId)
        {
            ModelState.AddModelError(string.Empty, "Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(model);
            return View(model);
        }

        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized();
        }

        var result = await _matchService.UpdateAsync(id, new MatchUpdateDto
        {
            SeasonId = model.SeasonId,
            HomeTeamId = model.HomeTeamId,
            AwayTeamId = model.AwayTeamId,
            MatchDate = model.MatchDate,
            HomeScore = model.HomeScore,
            AwayScore = model.AwayScore,
            StadiumName = model.StadiumName,
            RefereeName = model.RefereeName,
            VarRefereeName = model.VarRefereeName,
            AssistantReferee1Name = model.AssistantReferee1Name,
            AssistantReferee2Name = model.AssistantReferee2Name,
            FourthOfficialName = model.FourthOfficialName,
            AvarRefereeName = model.AvarRefereeName,
            ObserverName = model.ObserverName,
            Delegate1Name = model.Delegate1Name,
            Delegate2Name = model.Delegate2Name,
            Delegate3Name = model.Delegate3Name,
            Delegate4Name = model.Delegate4Name,
            Visibility = model.Visibility
        }, actorUserId);

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillSelectListsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Maç başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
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

        await FillOfficialOptionsAsync(model.RefereeOptions, model.ObserverOptions);
        await FillStadiumOptionsAsync(model.StadiumOptions);
    }

    private async Task FillSelectListsAsync(AdminMatchEditViewModel model)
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

        await FillOfficialOptionsAsync(model.RefereeOptions, model.ObserverOptions);
        await FillStadiumOptionsAsync(model.StadiumOptions);
    }

    private async Task FillStadiumOptionsAsync(List<string> stadiumOptions)
    {
        var stadiumsResult = await _matchService.GetDistinctStadiumNamesAsync();

        stadiumOptions.Clear();
        stadiumOptions.AddRange(
            stadiumsResult.Success && stadiumsResult.Data is not null
                ? stadiumsResult.Data
                : []);
    }

    private async Task FillOfficialOptionsAsync(List<string> refereeOptions, List<string> observerOptions)
    {
        var refereesResult = await _matchOfficialService.GetByTypeAsync(MatchOfficialType.Referee);

        refereeOptions.Clear();
        refereeOptions.AddRange(
            refereesResult.Success && refereesResult.Data is not null
                ? refereesResult.Data.Select(x => x.FullName)
                : []);

        var observersResult = await _matchOfficialService.GetByTypeAsync(MatchOfficialType.Observer);

        observerOptions.Clear();
        observerOptions.AddRange(
            observersResult.Success && observersResult.Data is not null
                ? observersResult.Data.Select(x => x.FullName)
                : []);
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
