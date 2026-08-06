namespace Varify.Application.DTOs.Matches;

public class MatchDetailDto
{
    public int Id { get; set; }

    public int SeasonId { get; set; }

    public string LeagueName { get; set; } = null!;

    public string SeasonName { get; set; } = null!;

    public int HomeTeamId { get; set; }

    public string HomeTeamName { get; set; } = null!;

    public string? HomeTeamLogoUrl { get; set; }

    public int AwayTeamId { get; set; }

    public string AwayTeamName { get; set; } = null!;

    public string? AwayTeamLogoUrl { get; set; }

    public DateTime MatchDate { get; set; }

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string? StadiumName { get; set; }

    public string? RefereeName { get; set; }

    public string? VarRefereeName { get; set; }

    public string Status { get; set; } = null!;

    public string Visibility { get; set; } = null!;

    public int IncidentCount { get; set; }
}
