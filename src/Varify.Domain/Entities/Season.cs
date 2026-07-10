using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class Season : AuditableEntity
{
    public int LeagueId { get; set; }

    public League League { get; set; } = null!;

    public string Name { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }

    public string? ExternalId { get; set; }

    public ICollection<Match> Matches { get; set; } = new List<Match>();
}
