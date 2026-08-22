using Microsoft.AspNetCore.Mvc;
using Varify.Application.Abstractions.Services;
using Varify.Web.Extensions;
using Varify.Web.ViewModels.Stats;

namespace Varify.Web.Controllers;

public class StatsController : Controller
{
    private readonly IStatsService _statsService;

    public StatsController(IStatsService statsService)
    {
        _statsService = statsService;
    }

    [HttpGet("/istatistikler")]
    public async Task<IActionResult> Index()
    {
        var result = await _statsService.GetStatsAsync(User.CanViewRestrictedMatches());

        var viewModel = new StatsPageViewModel();

        if (!result.Success || result.Data is null)
        {
            return View(viewModel);
        }

        viewModel.TopIncidentsByVotes = result.Data.TopIncidentsByVotes
            .Select(x => new TopIncidentItemViewModel
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Title = x.Title,
                IncidentType = x.IncidentType,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount
            })
            .ToList();

        viewModel.TopIncidentsByComments = result.Data.TopIncidentsByComments
            .Select(x => new TopIncidentItemViewModel
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Title = x.Title,
                IncidentType = x.IncidentType,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount
            })
            .ToList();

        viewModel.TopContributors = result.Data.TopContributors
            .Select(x => new TopContributorItemViewModel
            {
                DisplayName = x.DisplayName,
                ApprovedIncidentCount = x.ApprovedIncidentCount
            })
            .ToList();

        viewModel.TotalIncidents = result.Data.TotalIncidents;
        viewModel.TotalVotes = result.Data.TotalVotes;
        viewModel.TotalComments = result.Data.TotalComments;

        return View(viewModel);
    }
}
