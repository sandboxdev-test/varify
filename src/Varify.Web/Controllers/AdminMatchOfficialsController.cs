using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.MatchOfficials;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminMatchOfficialsController : Controller
{
    private readonly IMatchOfficialService _matchOfficialService;

    public AdminMatchOfficialsController(IMatchOfficialService matchOfficialService)
    {
        _matchOfficialService = matchOfficialService;
    }

    [HttpGet("/admin/match-officials")]
    public async Task<IActionResult> Index()
    {
        var result = await _matchOfficialService.GetAllAsync();

        var viewModel = new AdminMatchOfficialsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Officials = result.Data
            .Select(x => new AdminMatchOfficialListItemViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Type = x.Type.ToString()
            })
            .ToList();

        return View(viewModel);
    }

    [HttpGet("/admin/match-officials/create")]
    public IActionResult Create()
    {
        return View(new AdminMatchOfficialFormViewModel());
    }

    [HttpPost("/admin/match-officials/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] AdminMatchOfficialFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _matchOfficialService.CreateAsync(new MatchOfficialCreateDto
        {
            FullName = model.FullName,
            Type = model.Type
        });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Görevli başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/admin/match-officials/{id:int}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _matchOfficialService.GetByIdAsync(id);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new AdminMatchOfficialFormViewModel
        {
            Id = result.Data.Id,
            FullName = result.Data.FullName,
            Type = result.Data.Type
        };

        return View(viewModel);
    }

    [HttpPost("/admin/match-officials/{id:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromForm] AdminMatchOfficialFormViewModel model)
    {
        model.Id = id;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _matchOfficialService.UpdateAsync(id, new MatchOfficialUpdateDto
        {
            FullName = model.FullName,
            Type = model.Type
        });

        if (!result.Success)
        {
            AddErrorsToModelState(result.Errors, result.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Görevli başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/match-officials/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _matchOfficialService.DeleteAsync(id);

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
