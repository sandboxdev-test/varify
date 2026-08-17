using Varify.Application.Common;
using Varify.Application.DTOs.Incidents;

namespace Varify.Application.Abstractions.Services;

public interface IMatchIncidentService
{
    Task<Result<List<IncidentListDto>>> GetApprovedByMatchIdAsync(int matchId);

    Task<Result<IncidentDetailDto>> GetByIdAsync(
        int id,
        string? currentUserId = null,
        bool isAdminOrModerator = false);

    Task<Result<IncidentDetailDto>> CreateAsync(
        IncidentCreateDto request,
        string userId,
        bool isAdminOrModerator = false);

    Task<Result<IncidentDetailDto>> UpdateAsync(
        int id,
        IncidentUpdateDto request,
        string actorUserId);

    Task<Result<List<IncidentListDto>>> GetPendingAsync();

    Task<Result<PagedResult<IncidentListDto>>> GetPendingPagedAsync(int page, int pageSize);

    Task<Result<IncidentDetailDto>> ApproveAsync(int id, string approvedByUserId);

    Task<Result<IncidentDetailDto>> RejectAsync(int id, string rejectedByUserId);

    Task<Result<bool>> DeleteAsync(int id, string deletedByUserId);
}
