namespace Varify.Web.ViewModels.Home;

public class HomeIndexViewModel
{
    public List<HomeMatchViewModel> RecentMatches { get; set; } = [];

    public List<HomeMatchViewModel> UpcomingFixtures { get; set; } = [];

    public List<HomeStandingViewModel> Standings { get; set; } = [];

    public List<HomeIncidentViewModel> TrendIncidents { get; set; } = [];

    public List<HomeIncidentViewModel> WeeklyAgenda { get; set; } = [];

    public int TotalMatches { get; set; }

    public int TotalIncidents { get; set; }

    public int TotalVotes { get; set; }

    public int TotalComments { get; set; }
}
