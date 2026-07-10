using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;

namespace Varify.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminFixtureImportController : Controller
{
    private readonly IFixtureImportService _fixtureImportService;

    public AdminFixtureImportController(IFixtureImportService fixtureImportService)
    {
        _fixtureImportService = fixtureImportService;
    }

    [HttpGet("/admin/fixture-import")]
    public IActionResult Index()
    {
        return View();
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
}
