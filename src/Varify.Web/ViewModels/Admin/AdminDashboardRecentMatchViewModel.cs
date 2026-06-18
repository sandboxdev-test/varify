namespace Varify.Web.ViewModels.Admin;

public class AdminDashboardRecentMatchViewModel
{
    public int Id { get; set; }

    public string HomeTeamName { get; set; } = null!;

    public string? HomeTeamLogoUrl { get; set; }

    public string AwayTeamName { get; set; } = null!;

    public string? AwayTeamLogoUrl { get; set; }

    public string LeagueName { get; set; } = null!;

    public string SeasonName { get; set; } = null!;

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string Status { get; set; } = null!;

    public DateTime MatchDate { get; set; }
}
