using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Admin;
using Varify.Domain.Constants;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class UserAdminService : IUserAdminService
{
    private readonly VarifyDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLogService;

    public UserAdminService(
        VarifyDbContext context,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        _context = context;
        _userManager = userManager;
        _auditLogService = auditLogService;
    }

    public async Task<Result<PagedResult<UserListItemDto>>> GetPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query =
            from user in _context.Users
            join userRole in _context.UserRoles on user.Id equals userRole.UserId into userRoles
            from userRole in userRoles.DefaultIfEmpty()
            join role in _context.Roles on userRole.RoleId equals role.Id into roles
            from role in roles.DefaultIfEmpty()
            select new { user, RoleName = role != null ? role.Name : null };

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.user.DisplayName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new UserListItemDto
            {
                Id = x.user.Id,
                DisplayName = x.user.DisplayName,
                Email = x.user.Email ?? string.Empty,
                Role = x.RoleName ?? RoleNames.User,
                CreatedAt = x.user.CreatedAt,
                LastLoginAt = x.user.LastLoginAt,
                IsBanned = x.user.LockoutEnd.HasValue && x.user.LockoutEnd > DateTimeOffset.UtcNow,
                IsZinkMember = x.user.IsZinkMember
            })
            .ToListAsync();

        return Result<PagedResult<UserListItemDto>>.Ok(new PagedResult<UserListItemDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<bool>> ChangeRoleAsync(string targetUserId, string newRole, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(targetUserId) ||
            string.IsNullOrWhiteSpace(newRole) ||
            string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<bool>.Fail("Geçersiz istek.");
        }

        string[] validRoles = [RoleNames.Admin, RoleNames.Moderator, RoleNames.User];

        if (!validRoles.Contains(newRole))
        {
            return Result<bool>.Fail("Geçersiz rol.");
        }

        if (targetUserId == actorUserId)
        {
            return Result<bool>.Fail("Kendi rolünüzü değiştiremezsiniz.");
        }

        var targetUser = await _userManager.FindByIdAsync(targetUserId);

        if (targetUser is null)
        {
            return Result<bool>.Fail("Kullanıcı bulunamadı.");
        }

        var currentRoles = await _userManager.GetRolesAsync(targetUser);
        var currentRole = currentRoles.FirstOrDefault() ?? RoleNames.User;

        if (currentRole == newRole)
        {
            return Result<bool>.Fail("Kullanıcı zaten bu role sahip.");
        }

        if (currentRole == RoleNames.Admin)
        {
            var adminCount = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                where role.Name == RoleNames.Admin
                select userRole.UserId)
                .CountAsync();

            if (adminCount <= 1)
            {
                return Result<bool>.Fail("Platformda en az bir Admin kalmalıdır.");
            }
        }

        if (currentRoles.Count > 0)
        {
            await _userManager.RemoveFromRolesAsync(targetUser, currentRoles);
        }

        await _userManager.AddToRoleAsync(targetUser, newRole);

        await _auditLogService.LogAsync(
            actorUserId,
            "UserRoleChanged",
            nameof(ApplicationUser),
            0,
            $"TargetUserId={targetUserId}; OldRole={currentRole}; NewRole={newRole}");

        return Result<bool>.Ok(true, "Rol güncellendi.");
    }

    public async Task<Result<bool>> BanAsync(string targetUserId, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(targetUserId) || string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<bool>.Fail("Geçersiz istek.");
        }

        if (targetUserId == actorUserId)
        {
            return Result<bool>.Fail("Kendinizi engelleyemezsiniz.");
        }

        var targetUser = await _userManager.FindByIdAsync(targetUserId);

        if (targetUser is null)
        {
            return Result<bool>.Fail("Kullanıcı bulunamadı.");
        }

        var currentRoles = await _userManager.GetRolesAsync(targetUser);

        if (currentRoles.Contains(RoleNames.Admin))
        {
            var adminCount = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                where role.Name == RoleNames.Admin
                select userRole.UserId)
                .CountAsync();

            if (adminCount <= 1)
            {
                return Result<bool>.Fail("Platformda en az bir Admin kalmalıdır.");
            }
        }

        targetUser.LockoutEnabled = true;
        await _userManager.SetLockoutEndDateAsync(targetUser, DateTimeOffset.MaxValue);

        await _auditLogService.LogAsync(
            actorUserId,
            "UserBanned",
            nameof(ApplicationUser),
            0,
            $"TargetUserId={targetUserId}");

        return Result<bool>.Ok(true, "Kullanıcı engellendi.");
    }

    public async Task<Result<bool>> UnbanAsync(string targetUserId, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(targetUserId) || string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<bool>.Fail("Geçersiz istek.");
        }

        var targetUser = await _userManager.FindByIdAsync(targetUserId);

        if (targetUser is null)
        {
            return Result<bool>.Fail("Kullanıcı bulunamadı.");
        }

        await _userManager.SetLockoutEndDateAsync(targetUser, null);

        await _auditLogService.LogAsync(
            actorUserId,
            "UserUnbanned",
            nameof(ApplicationUser),
            0,
            $"TargetUserId={targetUserId}");

        return Result<bool>.Ok(true, "Kullanıcının engeli kaldırıldı.");
    }

    public async Task<Result<bool>> SetZinkMembershipAsync(string targetUserId, bool isMember, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(targetUserId) || string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<bool>.Fail("Geçersiz istek.");
        }

        var targetUser = await _userManager.FindByIdAsync(targetUserId);

        if (targetUser is null)
        {
            return Result<bool>.Fail("Kullanıcı bulunamadı.");
        }

        if (targetUser.IsZinkMember == isMember)
        {
            return Result<bool>.Fail(isMember
                ? "Kullanıcı zaten ZINK üyesi."
                : "Kullanıcı zaten ZINK üyesi değil.");
        }

        targetUser.IsZinkMember = isMember;
        await _userManager.UpdateAsync(targetUser);

        await _auditLogService.LogAsync(
            actorUserId,
            "UserZinkMembershipChanged",
            nameof(ApplicationUser),
            0,
            $"TargetUserId={targetUserId}; IsZinkMember={isMember}");

        return Result<bool>.Ok(true, isMember
            ? "Kullanıcı ZINK üyesi yapıldı."
            : "Kullanıcının ZINK üyeliği kaldırıldı.");
    }
}
