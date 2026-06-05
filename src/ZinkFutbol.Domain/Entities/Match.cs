using ZinkFutbol.Domain.Common;
using ZinkFutbol.Domain.Enums;

namespace ZinkFutbol.Domain.Entities;

public class Match : AuditableEntity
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

    public MatchStatus Status { get; set; } = MatchStatus.Scheduled;

    public ICollection<MatchIncident> Incidents { get; set; } = new List<MatchIncident>();
}