namespace ZinkFutbol.Web.ViewModels.Home;

public class HomeMatchViewModel
{
    public int Id { get; set; }

    public string LeagueName { get; set; } = null!;

    public string HomeTeamName { get; set; } = null!;

    public string HomeTeamShortName { get; set; } = null!;

    public string AwayTeamName { get; set; } = null!;

    public string AwayTeamShortName { get; set; } = null!;

    public DateTime MatchDate { get; set; }

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string Status { get; set; } = null!;
}