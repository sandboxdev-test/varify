using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class League : AuditableEntity
{
    public string Name { get; set; } = null!;

    public string Country { get; set; } = "Türkiye";

    public string? LogoUrl { get; set; }

    public string Slug { get; set; } = null!;

    public ICollection<Season> Seasons { get; set; } = new List<Season>();

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
