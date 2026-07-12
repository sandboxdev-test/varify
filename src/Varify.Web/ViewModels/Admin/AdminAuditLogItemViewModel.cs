namespace Varify.Web.ViewModels.Admin;

public class AdminAuditLogItemViewModel
{
    public int Id { get; set; }

    public string ActorUserId { get; set; } = null!;

    public string? ActorDisplayName { get; set; }

    public string Action { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; }
}
