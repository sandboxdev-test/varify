using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class PushSubscription : AuditableEntity
{
    public string UserId { get; set; } = null!;

    public string Endpoint { get; set; } = null!;

    public string P256dh { get; set; } = null!;

    public string Auth { get; set; } = null!;
}
