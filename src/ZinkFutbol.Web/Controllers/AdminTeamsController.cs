using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.DTOs.Teams;
using ZinkFutbol.Domain.Constants;
using ZinkFutbol.Web.ViewModels.Admin;

namespace ZinkFutbol.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class AdminTeamsController : Controller
{
    private readonly ITeamService _teamService;

    public AdminTeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpGet("/admin/teams")]
    public async Task<IActionResult> Index()
    {
        var result = await _teamService.GetAllAsync();

        var viewModel = new AdminTeamsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Teams = result.Data
            .Select(x => new AdminTeamListItemViewModel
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

    [HttpGet("/admin/teams/create")]
    public IActionResult Create()
    {
        return View(new AdminTeamFormViewModel
        {
            PrimaryColor = "#22C55E",
            SecondaryColor = "#111827"
        });
    }

    [HttpPost("/admin/teams/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminTeamFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _teamService.CreateAsync(new TeamCreateDto
        {
            Name = model.Name,
            ShortName = model.ShortName,
            LogoUrl = model.LogoUrl,
            PrimaryColor = model.PrimaryColor,
            SecondaryColor = model.SecondaryColor,
            Slug = model.Slug
        });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Takım başarıyla oluşturuldu.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/admin/teams/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _teamService.GetByIdAsync(id);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new AdminTeamFormViewModel
        {
            Id = result.Data.Id,
            Name = result.Data.Name,
            ShortName = result.Data.ShortName,
            LogoUrl = result.Data.LogoUrl,
            PrimaryColor = result.Data.PrimaryColor,
            SecondaryColor = result.Data.SecondaryColor,
            Slug = result.Data.Slug
        };

        return View(viewModel);
    }

    [HttpPost("/admin/teams/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [FromForm] AdminTeamFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _teamService.UpdateAsync(
            id,
            new TeamUpdateDto
            {
                Name = model.Name,
                ShortName = model.ShortName,
                LogoUrl = model.LogoUrl,
                PrimaryColor = model.PrimaryColor,
                SecondaryColor = model.SecondaryColor,
                Slug = model.Slug
            });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Takım başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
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