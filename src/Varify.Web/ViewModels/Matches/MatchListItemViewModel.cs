namespace Varify.Web.ViewModels.Matches;

public class MatchListItemViewModel
{
    public int Id { get; set; }

    public string LeagueName { get; set; } = null!;

    public string SeasonName { get; set; } = null!;

    public string HomeTeamName { get; set; } = null!;

    public string? HomeTeamLogoUrl { get; set; }

    public string AwayTeamName { get; set; } = null!;

    public string? AwayTeamLogoUrl { get; set; }

    public DateTime MatchDate { get; set; }

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string Status { get; set; } = null!;

    public string Visibility { get; set; } = null!;
}
