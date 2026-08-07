using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Infrastructure.Integrations.Scout;
using Varify.Web.ViewModels.Scout;

namespace Varify.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class ScoutController : Controller
{
    private const string DesktopAppFileName = "VarifyScout.exe";

    private readonly IScoutService _scoutService;
    private readonly ScoutApiOptions _scoutApiOptions;

    public ScoutController(IScoutService scoutService, IOptions<ScoutApiOptions> scoutApiOptions)
    {
        _scoutService = scoutService;
        _scoutApiOptions = scoutApiOptions.Value;
    }

    [HttpGet("/scout")]
    public IActionResult Index()
    {
        return View(new ScoutIndexViewModel());
    }

    [HttpGet("/scout/download")]
    public IActionResult Download()
    {
        // VarifyScout.exe is ~470MB (bundled PyTorch + Chromium) — well over GitHub's 100MB
        // limit, so it isn't committed to the repo. It's hosted on Cloudflare R2 instead
        // (uploaded manually after each rebuild; see services/scout-api/README.md).
        if (!string.IsNullOrWhiteSpace(_scoutApiOptions.DesktopAppUrl))
        {
            return Redirect(_scoutApiOptions.DesktopAppUrl);
        }

        var filePath = FindDesktopAppFile();

        if (filePath is null)
        {
            TempData["ErrorMessage"] = "Scout uygulaması bu ortamda bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var stream = System.IO.File.OpenRead(filePath);

        return File(stream, "application/vnd.microsoft.portable-executable", DesktopAppFileName);
    }

    private static string? FindDesktopAppFile()
    {
        var dockerBundlePath = Path.Combine(AppContext.BaseDirectory, "scout-desktop", DesktopAppFileName);

        if (System.IO.File.Exists(dockerBundlePath))
        {
            return dockerBundlePath;
        }

        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "services", "scout-api", "dist", DesktopAppFileName);

            if (System.IO.File.Exists(candidate))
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
