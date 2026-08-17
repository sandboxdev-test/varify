using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class TeamStanding : BaseEntity
{
    public int SeasonId { get; set; }

    public Season Season { get; set; } = null!;

    public int TeamId { get; set; }

    public Team Team { get; set; } = null!;

    public int Rank { get; set; }

    public int Played { get; set; }

    public int Won { get; set; }

    public int Drawn { get; set; }

    public int Lost { get; set; }

    public int GoalsFor { get; set; }

    public int GoalsAgainst { get; set; }

    public int Points { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
