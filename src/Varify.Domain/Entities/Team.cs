using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class Team : AuditableEntity
{
    public int? LeagueId { get; set; }

    public League? League { get; set; }

    public string Name { get; set; } = null!;

    public string ShortName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? PrimaryColor { get; set; }

    public string? SecondaryColor { get; set; }

    public string Slug { get; set; } = null!;

    public string? ExternalId { get; set; }

    public ICollection<Match> HomeMatches { get; set; } = new List<Match>();

    public ICollection<Match> AwayMatches { get; set; } = new List<Match>();
}
