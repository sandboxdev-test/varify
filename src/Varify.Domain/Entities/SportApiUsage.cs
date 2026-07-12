using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class SportApiUsage : BaseEntity
{
    public string YearMonth { get; set; } = null!;

    public int RequestCount { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
