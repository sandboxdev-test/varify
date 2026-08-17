using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminFixtureImportController : Controller
{
    private readonly IFixtureImportService _fixtureImportService;
    private readonly IStandingsService _standingsService;
    private readonly ISportApiUsageService _sportApiUsageService;

    public AdminFixtureImportController(
        IFixtureImportService fixtureImportService,
        IStandingsService standingsService,
        ISportApiUsageService sportApiUsageService)
    {
        _fixtureImportService = fixtureImportService;
        _standingsService = standingsService;
        _sportApiUsageService = sportApiUsageService;
    }

    [HttpGet("/admin/fixture-import")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var usage = await _sportApiUsageService.GetCurrentUsageAsync(cancellationToken);

        var viewModel = new FixtureImportIndexViewModel
        {
            RequestCount = usage.RequestCount,
            MonthlyLimit = usage.MonthlyLimit,
            RemainingRequests = usage.RemainingRequests
        };

        return View(viewModel);
    }

    [HttpPost("/admin/fixture-import/sync")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sync(CancellationToken cancellationToken)
    {
        var result = await _fixtureImportService.ImportSuperLigFixtureAsync(cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            $"{result.Message} " +
            $"Sezon: {result.Data.SeasonName} · " +
            $"Takım: {result.Data.TeamsCreated} yeni / {result.Data.TeamsUpdated} güncellendi · " +
            $"Maç: {result.Data.MatchesCreated} yeni / {result.Data.MatchesUpdated} güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/admin/fixture-import/standings-sync")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncStandings(CancellationToken cancellationToken)
    {
        var result = await _standingsService.SyncStandingsAsync(cancellationToken);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }
}
