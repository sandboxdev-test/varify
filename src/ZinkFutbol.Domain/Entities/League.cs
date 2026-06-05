using ZinkFutbol.Domain.Common;

namespace ZinkFutbol.Domain.Entities;

public class League : AuditableEntity
{
    public string Name { get; set; } = null!;

    public string Country { get; set; } = "Türkiye";

    public string? LogoUrl { get; set; }

    public string Slug { get; set; } = null!;

    public ICollection<Season> Seasons { get; set; } = new List<Season>();
}