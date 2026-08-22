using Varify.Application.Common;
using Varify.Application.DTOs.Matches;
using Varify.Domain.Enums;

namespace Varify.Application.Abstractions.Services;

public interface IMatchService
{
    Task<Result<List<MatchListDto>>> GetAllAsync(bool canViewRestricted);

    Task<Result<PagedResult<MatchListDto>>> GetFilteredAsync(MatchFilterDto filter, bool canViewRestricted);

    Task<Result<MatchDetailDto>> GetByIdAsync(int id, bool canViewRestricted);

    Task<Result<MatchDetailDto>> CreateAsync(MatchCreateDto request);

    Task<Result<MatchDetailDto>> UpdateAsync(int id, MatchUpdateDto request, string actorUserId);

    Task<Result<PagedResult<AdminMatchListDto>>> GetAllForAdminAsync(
        bool includeDeleted,
        int? teamId,
        string? search,
        int page,
        int pageSize);

    Task<Result<bool>> DeleteAsync(int id, string deletedByUserId);

    Task<Result<bool>> RestoreAsync(int id, string restoredByUserId);

    Task<Result<bool>> PermanentlyDeleteAsync(int id, string deletedByUserId);

    Task<Result<bool>> SetVisibilityAsync(int id, MatchVisibility visibility, string actorUserId);

    Task<Result<List<string>>> GetDistinctStadiumNamesAsync();
}
