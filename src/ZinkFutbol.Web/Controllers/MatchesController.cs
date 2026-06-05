using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Web.ViewModels.Matches;

namespace ZinkFutbol.Web.Controllers;

public class MatchesController : Controller
{
    private readonly IMatchService _matchService;
    private readonly IMatchIncidentService _incidentService;

    public MatchesController(
        IMatchService matchService,
        IMatchIncidentService incidentService)
    {
        _matchService = matchService;
        _incidentService = incidentService;
    }

    [HttpGet("/matches")]
    public async Task<IActionResult> Index()
    {
        var result = await _matchService.GetAllAsync();

        var viewModel = new MatchListPageViewModel();

        if (!result.Success || result.Data is null)
        {
            return View(viewModel);
        }

        viewModel.Matches = result.Data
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
                Status = x.Status
            })
            .ToList();

        return View(viewModel);
    }

    [HttpGet("/matches/{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var matchResult = await _matchService.GetByIdAsync(id);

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
            Status = matchResult.Data.Status,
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