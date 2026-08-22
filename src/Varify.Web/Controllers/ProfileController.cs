using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Profile;
using Varify.Web.ViewModels.Profile;
using Varify.Web.ViewModels.Shared;

namespace Varify.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profileService;
    private readonly ITeamService _teamService;
    private readonly IPushNotificationService _pushNotificationService;

    public ProfileController(
        IProfileService profileService,
        ITeamService teamService,
        IPushNotificationService pushNotificationService)
    {
        _profileService = profileService;
        _teamService = teamService;
        _pushNotificationService = pushNotificationService;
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
    public async Task<IActionResult> MyIncidents([FromQuery] int page = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        const int pageSize = 15;
        var result = await _profileService.GetMyIncidentsPagedAsync(userId, page, pageSize);

        var viewModel = new MyIncidentsViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        viewModel.Incidents = result.Data.Items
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

        viewModel.Pagination = new PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(MyIncidents),
            ControllerName = "Profile",
            RouteValues = []
        };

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
            TeamOptions = teamOptions,
            PushNotificationsAvailable = _pushNotificationService.IsConfigured
        };
    }
}
