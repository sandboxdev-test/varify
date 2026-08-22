using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Teams;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminTeamsController : Controller
{
    private readonly ITeamService _teamService;
    private readonly ILeagueService _leagueService;
    private readonly IFileStorageService _fileStorageService;

    public AdminTeamsController(
        ITeamService teamService,
        ILeagueService leagueService,
        IFileStorageService fileStorageService)
    {
        _teamService = teamService;
        _leagueService = leagueService;
        _fileStorageService = fileStorageService;
    }

    [HttpGet("/admin/teams")]
    public async Task<IActionResult> Index(int? leagueId)
    {
        var result = await _teamService.GetAllAsync();

        var viewModel = new AdminTeamsViewModel
        {
            LeagueId = leagueId
        };

        await FillLeagueFilterOptionsAsync(viewModel);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        var teams = result.Data.AsEnumerable();

        if (leagueId.HasValue)
        {
            teams = teams.Where(x => x.LeagueId == leagueId.Value);
        }

        viewModel.Teams = teams
            .Select(x => new AdminTeamListItemViewModel
            {
                Id = x.Id,
                LeagueId = x.LeagueId,
                LeagueName = x.LeagueName,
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
    public async Task<IActionResult> Create()
    {
        var viewModel = new AdminTeamFormViewModel
        {
            PrimaryColor = "#22C55E",
            SecondaryColor = "#111827"
        };

        await FillLeagueOptionsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("/admin/teams/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminTeamFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        var result = await _teamService.CreateAsync(new TeamCreateDto
        {
            LeagueId = model.LeagueId,
            Name = model.Name,
            ShortName = model.ShortName,
            LogoUrl = null,
            PrimaryColor = model.PrimaryColor,
            SecondaryColor = model.SecondaryColor
        });

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        if (model.LogoFile is not null && model.LogoFile.Length > 0)
        {
            var uploadResult = await _fileStorageService.UploadTeamLogoAsync(model.LogoFile, result.Data.Id);

            if (uploadResult.Success && uploadResult.Data is not null)
            {
                await _teamService.UpdateAsync(
                    result.Data.Id,
                    new TeamUpdateDto
                    {
                        LeagueId = result.Data.LeagueId,
                        Name = result.Data.Name,
                        ShortName = result.Data.ShortName,
                        LogoUrl = uploadResult.Data.FileUrl,
                        PrimaryColor = result.Data.PrimaryColor,
                        SecondaryColor = result.Data.SecondaryColor
                    });
            }
            else
            {
                TempData["ErrorMessage"] = $"Takım oluşturuldu ancak logo yüklenemedi: {uploadResult.Message}";
            }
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
            LeagueId = result.Data.LeagueId,
            Name = result.Data.Name,
            ShortName = result.Data.ShortName,
            LogoUrl = result.Data.LogoUrl,
            PrimaryColor = result.Data.PrimaryColor,
            SecondaryColor = result.Data.SecondaryColor
        };

        await FillLeagueOptionsAsync(viewModel);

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
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        var logoUrl = model.LogoUrl;

        if (model.LogoFile is not null && model.LogoFile.Length > 0)
        {
            var uploadResult = await _fileStorageService.UploadTeamLogoAsync(model.LogoFile, id);

            if (!uploadResult.Success || uploadResult.Data is null)
            {
                AddErrorsToModelState(uploadResult.Errors, uploadResult.Message);
                await FillLeagueOptionsAsync(model);
                return View(model);
            }

            logoUrl = uploadResult.Data.FileUrl;
        }

        var result = await _teamService.UpdateAsync(
            id,
            new TeamUpdateDto
            {
                LeagueId = model.LeagueId,
                Name = model.Name,
                ShortName = model.ShortName,
                LogoUrl = logoUrl,
                PrimaryColor = model.PrimaryColor,
                SecondaryColor = model.SecondaryColor
            });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            await FillLeagueOptionsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Takım başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/teams/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _teamService.DeleteAsync(id);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    private async Task FillLeagueOptionsAsync(AdminTeamFormViewModel model)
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
    }

    private async Task FillLeagueFilterOptionsAsync(AdminTeamsViewModel model)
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
