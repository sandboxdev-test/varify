using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Domain.Constants;
using Varify.Web.ViewModels.Admin;

namespace Varify.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Moderator}")]
public class AdminDashboardController : Controller
{
    private readonly IAdminDashboardService _dashboardService;

    public AdminDashboardController(IAdminDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("/admin/dashboard")]
    public async Task<IActionResult> Index()
    {
        var result = await _dashboardService.GetDashboardAsync();

        var viewModel = new AdminDashboardViewModel();

        if (!result.Success || result.Data is null)
        {
            TempData["ErrorMessage"] = result.Message;
            return View(viewModel);
        }

        var data = result.Data;

        viewModel.TotalUsers = data.TotalUsers;
        viewModel.TotalTeams = data.TotalTeams;
        viewModel.TotalLeagues = data.TotalLeagues;
        viewModel.TotalSeasons = data.TotalSeasons;
        viewModel.TotalMatches = data.TotalMatches;
        viewModel.TotalIncidents = data.TotalIncidents;
        viewModel.PendingIncidents = data.PendingIncidents;
        viewModel.ApprovedIncidents = data.ApprovedIncidents;
        viewModel.RejectedIncidents = data.RejectedIncidents;
        viewModel.TotalComments = data.TotalComments;
        viewModel.TotalVotes = data.TotalVotes;

        viewModel.RecentIncidents = data.RecentIncidents
            .Select(x => new AdminDashboardRecentIncidentViewModel
            {
                Id = x.Id,
                Title = x.Title,
                MatchTitle = x.MatchTitle,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToList();

        viewModel.RecentMatches = data.RecentMatches
            .Select(x => new AdminDashboardRecentMatchViewModel
            {
                Id = x.Id,
                HomeTeamName = x.HomeTeamName,
                HomeTeamLogoUrl = x.HomeTeamLogoUrl,
                AwayTeamName = x.AwayTeamName,
                AwayTeamLogoUrl = x.AwayTeamLogoUrl,
                LeagueName = x.LeagueName,
                SeasonName = x.SeasonName,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status,
                MatchDate = x.MatchDate
            })
            .ToList();

        return View(viewModel);
    }
}
