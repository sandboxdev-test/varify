using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Application.DTOs.Matches;
using Varify.Web.Extensions;
using Varify.Web.ViewModels.Matches;
using Varify.Web.ViewModels.Shared;

namespace Varify.Web.Controllers;

public class MatchesController : Controller
{
    private readonly IMatchService _matchService;
    private readonly IMatchIncidentService _incidentService;
    private readonly ILeagueService _leagueService;
    private readonly ITeamService _teamService;

    public MatchesController(
        IMatchService matchService,
        IMatchIncidentService incidentService,
        ILeagueService leagueService,
        ITeamService teamService)
    {
        _matchService = matchService;
        _incidentService = incidentService;
        _leagueService = leagueService;
        _teamService = teamService;
    }

    [HttpGet("/matches")]
    public async Task<IActionResult> Index(
        [FromQuery] int page = 1,
        [FromQuery] int? leagueId = null,
        [FromQuery] int? teamId = null,
        [FromQuery] string? search = null)
    {
        var filter = new MatchFilterDto
        {
            Page = page,
            PageSize = 15,
            LeagueId = leagueId,
            TeamId = teamId,
            Search = search
        };

        var result = await _matchService.GetFilteredAsync(filter, User.CanViewRestrictedMatches());

        var viewModel = new MatchListPageViewModel
        {
            Search = search,
            LeagueId = leagueId,
            TeamId = teamId
        };

        var leaguesResult = await _leagueService.GetAllAsync();
        if (leaguesResult.Success && leaguesResult.Data is not null)
        {
            viewModel.Leagues = leaguesResult.Data
                .OrderBy(x => x.Name)
                .Select(x => (x.Id, x.Name))
                .ToList();
        }

        var teamsResult = await _teamService.GetAllAsync();
        if (teamsResult.Success && teamsResult.Data is not null)
        {
            viewModel.Teams = teamsResult.Data
                .OrderBy(x => x.Name)
                .Select(x => (x.Id, x.Name))
                .ToList();
        }

        if (!result.Success || result.Data is null)
        {
            return View(viewModel);
        }

        viewModel.Matches = result.Data.Items
            .Select(x => new MatchListItemViewModel
            {
                Id = x.Id,
                LeagueName = x.LeagueName,
                SeasonName = x.SeasonName,
                HomeTeamName = x.HomeTeamName,
                HomeTeamLogoUrl = x.HomeTeamLogoUrl,
                AwayTeamName = x.AwayTeamName,
                AwayTeamLogoUrl = x.AwayTeamLogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status,
                Visibility = x.Visibility
            })
            .ToList();

        viewModel.Pagination = new PaginationViewModel
        {
            CurrentPage = result.Data.Page,
            TotalPages = result.Data.TotalPages,
            TotalCount = result.Data.TotalCount,
            ActionName = nameof(Index),
            ControllerName = "Matches",
            RouteValues = new Dictionary<string, string?>
            {
                ["search"] = search,
                ["leagueId"] = leagueId?.ToString(),
                ["teamId"] = teamId?.ToString()
            }
        };

        return View(viewModel);
    }

    [HttpGet("/matches/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var matchResult = await _matchService.GetByIdAsync(id, User.CanViewRestrictedMatches());

        if (!matchResult.Success || matchResult.Data is null)
        {
            return NotFound();
        }

        var incidentsResult = await _incidentService.GetApprovedByMatchIdAsync(id);

        var viewModel = new MatchDetailPageViewModel
        {
            Id = matchResult.Data.Id,
            LeagueName = matchResult.Data.LeagueName,
            SeasonName = matchResult.Data.SeasonName,
            HomeTeamName = matchResult.Data.HomeTeamName,
            HomeTeamLogoUrl = matchResult.Data.HomeTeamLogoUrl,
            AwayTeamName = matchResult.Data.AwayTeamName,
            AwayTeamLogoUrl = matchResult.Data.AwayTeamLogoUrl,
            MatchDate = matchResult.Data.MatchDate,
            HomeScore = matchResult.Data.HomeScore,
            AwayScore = matchResult.Data.AwayScore,
            StadiumName = matchResult.Data.StadiumName,
            RefereeName = matchResult.Data.RefereeName,
            VarRefereeName = matchResult.Data.VarRefereeName,
            AssistantReferee1Name = matchResult.Data.AssistantReferee1Name,
            AssistantReferee2Name = matchResult.Data.AssistantReferee2Name,
            FourthOfficialName = matchResult.Data.FourthOfficialName,
            AvarRefereeName = matchResult.Data.AvarRefereeName,
            ObserverName = matchResult.Data.ObserverName,
            Delegate1Name = matchResult.Data.Delegate1Name,
            Delegate2Name = matchResult.Data.Delegate2Name,
            Delegate3Name = matchResult.Data.Delegate3Name,
            Delegate4Name = matchResult.Data.Delegate4Name,
            Status = matchResult.Data.Status,
            Visibility = matchResult.Data.Visibility,
            IncidentCount = matchResult.Data.IncidentCount
        };

        if (incidentsResult.Success && incidentsResult.Data is not null)
        {
            viewModel.Incidents = incidentsResult.Data
                .Select(x => new MatchIncidentItemViewModel
                {
                    Id = x.Id,
                    MatchId = x.MatchId,
                    Minute = x.Minute,
                    ExtraMinute = x.ExtraMinute,
                    IncidentType = x.IncidentType,
                    Title = x.Title,
                    RefereeDecision = x.RefereeDecision,
                    VarDecision = x.VarDecision,
                    CommentCount = x.CommentCount,
                    VoteCount = x.VoteCount,
                    CreatedAt = x.CreatedAt
                })
                .ToList();
        }

        return View(viewModel);
    }
}
