using System.IO.Compression;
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

    [HttpGet("/scout/download")]
    public IActionResult Download()
    {
        var sourceDir = FindScoutApiBundleDirectory();

        if (sourceDir is null)
        {
            TempData["ErrorMessage"] = "Scout servisi paketi bu ortamda bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var memoryStream = new MemoryStream();

        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var filePath in Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories))
            {
                var relativePath = Path.GetRelativePath(sourceDir, filePath).Replace('\\', '/');

                if (relativePath.Contains("venv/", StringComparison.OrdinalIgnoreCase) ||
                    relativePath.Contains("__pycache__/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                archive.CreateEntryFromFile(filePath, "scout-api/" + relativePath, CompressionLevel.Optimal);
            }
        }

        memoryStream.Position = 0;

        return File(memoryStream, "application/zip", "varify-scout-api.zip");
    }

    private static string? FindScoutApiBundleDirectory()
    {
        var dockerBundlePath = Path.Combine(AppContext.BaseDirectory, "scout-api-bundle");

        if (Directory.Exists(dockerBundlePath))
        {
            return dockerBundlePath;
        }

        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "services", "scout-api");

            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        return null;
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
