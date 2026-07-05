namespace Varify.Application.Abstractions.Services;

public interface IAuditLogService
{
    Task LogAsync(
        string actorUserId,
        string action,
        string entityType,
        int entityId,
        string? details = null);
}
