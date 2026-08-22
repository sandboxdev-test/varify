using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Seasons;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminSeasonsController : Controller
{
    private readonly ISeasonService _seasonService;
    private readonly ILeagueService _leagueService;

    public AdminSeasonsController(
        ISeasonService seasonService,
        ILeagueService leagueService)
    {
        _seasonService = seasonService;
        _leagueService = leagueService;
    }

    [HttpGet("/admin/seasons")]
    public async Task<IActionResult> Index()
    {
        var result = await _seasonService.GetAllAsync();

        var viewModel = new AdminSeasonsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Seasons = result.Data
            .Select(x => new AdminSeasonListItemViewModel
            {
                Id = x.Id,
                LeagueId = x.LeagueId,
                LeagueName = x.LeagueName,
                Name = x.Name,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive
            })
            .ToList();

        return View(viewModel);
    }

    [HttpGet("/admin/seasons/create")]
    public async Task<IActionResult> Create()
    {
        var viewModel = new AdminSeasonFormViewModel
        {
            Name = $"{DateTime.Now.Year}/{DateTime.Now.Year + 1}",
            IsActive = true
        };

        await FillLeagueOptionsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("/admin/seasons/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminSeasonFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        var result = await _seasonService.CreateAsync(new SeasonCreateDto
        {
            LeagueId = model.LeagueId,
            Name = model.Name,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            IsActive = model.IsActive
        });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Sezon başarıyla oluşturuldu.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/admin/seasons/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _seasonService.GetByIdAsync(id);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new AdminSeasonFormViewModel
        {
            Id = result.Data.Id,
            LeagueId = result.Data.LeagueId,
            Name = result.Data.Name,
            StartDate = result.Data.StartDate,
            EndDate = result.Data.EndDate,
            IsActive = result.Data.IsActive
        };

        await FillLeagueOptionsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("/admin/seasons/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [FromForm] AdminSeasonFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        var result = await _seasonService.UpdateAsync(
            id,
            new SeasonUpdateDto
            {
                LeagueId = model.LeagueId,
                Name = model.Name,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                IsActive = model.IsActive
            });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Sezon başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/seasons/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _seasonService.DeleteAsync(id);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    private async Task FillLeagueOptionsAsync(AdminSeasonFormViewModel model)
    {
        var leaguesResult = await _leagueService.GetAllAsync();

        model.LeagueOptions = leaguesResult.Success && leaguesResult.Data is not null
            ? leaguesResult.Data
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.Name} ({x.Country})",
                    Selected = x.Id == model.LeagueId
                })
                .ToList()
            : [];

        if (model.LeagueId == 0 && model.LeagueOptions.Any())
        {
            var firstLeague = model.LeagueOptions.First();

            if (int.TryParse(firstLeague.Value, out var leagueId))
            {
                model.LeagueId = leagueId;
                firstLeague.Selected = true;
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
