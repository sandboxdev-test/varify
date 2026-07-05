using Varify.Application.Abstractions.Services;
using Varify.Domain.Entities;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class AuditLogService : IAuditLogService
{
    private readonly VarifyDbContext _context;

    public AuditLogService(VarifyDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        string actorUserId,
        string action,
        string entityType,
        int entityId,
        string? details = null)
    {
        var auditLog = new AuditLog
        {
            ActorUserId = actorUserId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            CreatedAt = DateTime.UtcNow
        };

        await _context.AuditLogs.AddAsync(auditLog);
        await _context.SaveChangesAsync();
    }
}
