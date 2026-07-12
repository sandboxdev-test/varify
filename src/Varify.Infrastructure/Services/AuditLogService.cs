using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Admin;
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

    public async Task<Result<PagedResult<AuditLogDto>>> GetPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query =
            from log in _context.AuditLogs.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on log.ActorUserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            orderby log.CreatedAt descending
            select new AuditLogDto
            {
                Id = log.Id,
                ActorUserId = log.ActorUserId,
                ActorDisplayName = user != null ? user.DisplayName : null,
                Action = log.Action,
                EntityType = log.EntityType,
                EntityId = log.EntityId,
                Details = log.Details,
                CreatedAt = log.CreatedAt
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<PagedResult<AuditLogDto>>.Ok(new PagedResult<AuditLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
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
