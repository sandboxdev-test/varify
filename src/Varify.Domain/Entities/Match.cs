using Varify.Domain.Common;
using Varify.Domain.Enums;

namespace Varify.Domain.Entities;

public class Match : SoftDeleteEntity
{
    public int SeasonId { get; set; }

    public Season Season { get; set; } = null!;

    public int HomeTeamId { get; set; }

    public Team HomeTeam { get; set; } = null!;

    public int AwayTeamId { get; set; }

    public Team AwayTeam { get; set; } = null!;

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

    public MatchStatus Status { get; set; } = MatchStatus.Scheduled;

    public int? Round { get; set; }

    public string? ExternalId { get; set; }

    public MatchVisibility Visibility { get; set; } = MatchVisibility.ZinkOnly;

    public ICollection<MatchIncident> Incidents { get; set; } = new List<MatchIncident>();
}
