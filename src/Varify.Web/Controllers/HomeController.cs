using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Web.Extensions;
using Varify.Web.ViewModels.Home;

namespace Varify.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHomeFeedService _homeFeedService;

    public HomeController(IHomeFeedService homeFeedService)
    {
        _homeFeedService = homeFeedService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _homeFeedService.GetHomeFeedAsync(User.CanViewRestrictedMatches());

        if (!result.Success || result.Data is null)
        {
            return View(new HomeIndexViewModel());
        }

        var viewModel = new HomeIndexViewModel
        {
            TotalMatches = result.Data.TotalMatches,
            TotalIncidents = result.Data.TotalIncidents,
            TotalVotes = result.Data.TotalVotes,
            TotalComments = result.Data.TotalComments,

            RecentMatches = result.Data.RecentMatches
                .Select(x => new HomeMatchViewModel
                {
                    Id = x.Id,
                    LeagueName = x.LeagueName,
                    HomeTeamName = x.HomeTeamName,
                    HomeTeamShortName = x.HomeTeamShortName,
                    AwayTeamName = x.AwayTeamName,
                    AwayTeamShortName = x.AwayTeamShortName,
                    MatchDate = x.MatchDate,
                    HomeScore = x.HomeScore,
                    AwayScore = x.AwayScore,
                    Status = x.Status
                })
                .ToList(),

            TrendIncidents = result.Data.TrendIncidents
                .Select(x => new HomeIncidentViewModel
                {
                    Id = x.Id,
                    MatchId = x.MatchId,
                    MatchTitle = x.MatchTitle,
                    Minute = x.Minute,
                    ExtraMinute = x.ExtraMinute,
                    IncidentType = x.IncidentType,
                    Title = x.Title,
                    Description = x.Description,
                    RefereeDecision = x.RefereeDecision,
                    VarDecision = x.VarDecision,
                    CommentCount = x.CommentCount,
                    VoteCount = x.VoteCount,
                    NoPercentage = x.NoPercentage
                })
                .ToList(),

            WeeklyAgenda = result.Data.WeeklyAgenda
                .Select(x => new HomeIncidentViewModel
                {
                    Id = x.Id,
                    MatchId = x.MatchId,
                    MatchTitle = x.MatchTitle,
                    Minute = x.Minute,
                    ExtraMinute = x.ExtraMinute,
                    IncidentType = x.IncidentType,
                    Title = x.Title,
                    Description = x.Description,
                    RefereeDecision = x.RefereeDecision,
                    VarDecision = x.VarDecision,
                    CommentCount = x.CommentCount,
                    VoteCount = x.VoteCount,
                    NoPercentage = x.NoPercentage
                })
                .ToList()
        };

        return View(viewModel);
    }
}
