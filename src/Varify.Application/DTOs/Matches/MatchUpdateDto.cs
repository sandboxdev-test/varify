using Varify.Domain.Enums;

namespace Varify.Application.DTOs.Matches;

public class MatchUpdateDto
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

    public string? AssistantReferee1Name { get; set; }

    public string? AssistantReferee2Name { get; set; }

    public string? FourthOfficialName { get; set; }

    public string? AvarRefereeName { get; set; }

    public string? ObserverName { get; set; }

    public string? Delegate1Name { get; set; }

    public string? Delegate2Name { get; set; }

    public string? Delegate3Name { get; set; }

    public string? Delegate4Name { get; set; }

    public MatchVisibility Visibility { get; set; } = MatchVisibility.ZinkOnly;
}
