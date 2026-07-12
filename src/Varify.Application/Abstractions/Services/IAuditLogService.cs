using Varify.Application.Common;
using Varify.Application.DTOs.Admin;

namespace Varify.Application.Abstractions.Services;

public interface IAuditLogService
{
    Task LogAsync(
        string actorUserId,
        string action,
        string entityType,
        int entityId,
        string? details = null);

    Task<Result<PagedResult<AuditLogDto>>> GetPagedAsync(int page, int pageSize);
}
