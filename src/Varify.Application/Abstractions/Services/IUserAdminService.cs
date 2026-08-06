using Varify.Application.Common;
using Varify.Application.DTOs.Admin;

namespace Varify.Application.Abstractions.Services;

public interface IUserAdminService
{
    Task<Result<PagedResult<UserListItemDto>>> GetPagedAsync(int page, int pageSize);

    Task<Result<bool>> ChangeRoleAsync(string targetUserId, string newRole, string actorUserId);

    Task<Result<bool>> BanAsync(string targetUserId, string actorUserId);

    Task<Result<bool>> UnbanAsync(string targetUserId, string actorUserId);

    Task<Result<bool>> SetZinkMembershipAsync(string targetUserId, bool isMember, string actorUserId);
}
