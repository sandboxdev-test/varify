using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.DTOs.Profile;
using ZinkFutbol.Web.ViewModels.Profile;

namespace ZinkFutbol.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profileService;
    private readonly ITeamService _teamService;

    public ProfileController(
        IProfileService profileService,
        ITeamService teamService)
    {
        _profileService = profileService;
        _teamService = teamService;
    }

    [HttpGet("/profile")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _profileService.GetProfileAsync(userId);

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction("Index", "Home");
        }

        var viewModel = await BuildViewModelAsync(result.Data);

        return View(viewModel);
    }

    [HttpPost("/profile/favorite-team")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFavoriteTeam([FromForm] int? favoriteTeamId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _profileService.UpdateFavoriteTeamAsync(
            userId,
            new UpdateFavoriteTeamDto
            {
                FavoriteTeamId = favoriteTeamId
            });

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Favori takımın güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/my/incidents")]
    public async Task<IActionResult> MyIncidents()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var result = await _profileService.GetMyIncidentsAsync(userId);

        var viewModel = new MyIncidentsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Incidents = result.Data
            .Select(x => new MyIncidentListItemViewModel
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType,
                Title = x.Title,
                Status = x.Status,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        return View(viewModel);
    }

    private async Task<ProfileViewModel> BuildViewModelAsync(ProfileDto profile)
    {
        var teamsResult = await _teamService.GetAllAsync();

        var teamOptions = teamsResult.Success && teamsResult.Data is not null
            ? teamsResult.Data
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name,
                    Selected = x.Id == profile.FavoriteTeamId
                })
                .ToList()
            : [];

        return new ProfileViewModel
        {
            UserId = profile.UserId,
            DisplayName = profile.DisplayName,
            Email = profile.Email,
            FavoriteTeamId = profile.FavoriteTeamId,
            FavoriteTeamName = profile.FavoriteTeamName,
            FavoriteTeamShortName = profile.FavoriteTeamShortName,
            FavoriteTeamLogoUrl = profile.FavoriteTeamLogoUrl,
            Roles = profile.Roles,
            CreatedAt = profile.CreatedAt,
            LastLoginAt = profile.LastLoginAt,
            TeamOptions = teamOptions
        };
    }
}