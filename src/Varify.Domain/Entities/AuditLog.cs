using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class AuditLog : BaseEntity
{
    public string ActorUserId { get; set; } = null!;

    public string Action { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
