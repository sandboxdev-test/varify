using Varify.Application.DTOs.Standings;

namespace Varify.Application.DTOs.Home;

public class HomeFeedDto
{
    public List<HomeFeedMatchDto> RecentMatches { get; set; } = [];

    public List<HomeFeedMatchDto> UpcomingFixtures { get; set; } = [];

    public List<StandingDto> Standings { get; set; } = [];

    public List<HomeFeedIncidentDto> TrendIncidents { get; set; } = [];

    public List<HomeFeedIncidentDto> WeeklyAgenda { get; set; } = [];

    public int TotalMatches { get; set; }

    public int TotalIncidents { get; set; }

    public int TotalVotes { get; set; }

    public int TotalComments { get; set; }
}
