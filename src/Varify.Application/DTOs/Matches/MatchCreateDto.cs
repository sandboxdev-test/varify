using Varify.Domain.Enums;

namespace Varify.Application.DTOs.Matches;

public class MatchCreateDto
{
    public int SeasonId { get; set; }

    public int HomeTeamId { get; set; }

    public int AwayTeamId { get; set; }

    public DateTime MatchDate { get; set; }

    public int? HomeScore { get; set; }

    public int? AwayScore { get; set; }

    public string? StadiumName { get; set; }

    public string? RefereeName { get; set; }

    public string? VarRefereeName { get; set; }

    public MatchVisibility Visibility { get; set; } = MatchVisibility.ZinkOnly;
}
