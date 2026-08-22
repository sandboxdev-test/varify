using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Leagues;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminLeaguesController : Controller
{
    private readonly ILeagueService _leagueService;
    private readonly IFileStorageService _fileStorageService;

    public AdminLeaguesController(
        ILeagueService leagueService,
        IFileStorageService fileStorageService)
    {
        _leagueService = leagueService;
        _fileStorageService = fileStorageService;
    }

    [HttpGet("/admin/leagues")]
    public async Task<IActionResult> Index()
    {
        var result = await _leagueService.GetAllAsync();

        var viewModel = new AdminLeaguesViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Leagues = result.Data
            .Select(x => new AdminLeagueListItemViewModel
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

    [HttpGet("/admin/leagues/create")]
    public IActionResult Create()
    {
        return View(new AdminLeagueFormViewModel
        {
            Country = "Türkiye"
        });
    }

    [HttpPost("/admin/leagues/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminLeagueFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _leagueService.CreateAsync(new LeagueCreateDto
        {
            Name = model.Name,
            Country = model.Country,
            LogoUrl = null,
            Slug = model.Slug
        });

        if (!result.Success || result.Data is null)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        if (model.LogoFile is not null && model.LogoFile.Length > 0)
        {
            var uploadResult = await _fileStorageService.UploadLeagueLogoAsync(model.LogoFile, result.Data.Id);

            if (uploadResult.Success && uploadResult.Data is not null)
            {
                await _leagueService.UpdateAsync(
                    result.Data.Id,
                    new LeagueUpdateDto
                    {
                        Name = result.Data.Name,
                        Country = result.Data.Country,
                        LogoUrl = uploadResult.Data.FileUrl,
                        Slug = result.Data.Slug
                    });
            }
            else
            {
                TempData["ErrorMessage"] = $"Lig oluşturuldu ancak logo yüklenemedi: {uploadResult.Message}";
            }
        }

        TempData["SuccessMessage"] = "Lig başarıyla oluşturuldu.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/admin/leagues/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _leagueService.GetByIdAsync(id);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new AdminLeagueFormViewModel
        {
            Id = result.Data.Id,
            Name = result.Data.Name,
            Country = result.Data.Country,
            LogoUrl = result.Data.LogoUrl,
            Slug = result.Data.Slug
        };

        return View(viewModel);
    }

    [HttpPost("/admin/leagues/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [FromForm] AdminLeagueFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var logoUrl = model.LogoUrl;

        if (model.LogoFile is not null && model.LogoFile.Length > 0)
        {
            var uploadResult = await _fileStorageService.UploadLeagueLogoAsync(model.LogoFile, id);

            if (!uploadResult.Success || uploadResult.Data is null)
            {
                AddErrorsToModelState(uploadResult.Errors, uploadResult.Message);
                return View(model);
            }

            logoUrl = uploadResult.Data.FileUrl;
        }

        var result = await _leagueService.UpdateAsync(
            id,
            new LeagueUpdateDto
            {
                Name = model.Name,
                Country = model.Country,
                LogoUrl = logoUrl,
                Slug = model.Slug
            });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Lig başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/leagues/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _leagueService.DeleteAsync(id);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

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
