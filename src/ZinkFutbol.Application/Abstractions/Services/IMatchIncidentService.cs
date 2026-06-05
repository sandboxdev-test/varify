using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Incidents;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IMatchIncidentService
{
    Task<Result<List<IncidentListDto>>> GetApprovedByMatchIdAsync(int matchId);

    Task<Result<IncidentDetailDto>> GetByIdAsync(int id, string? currentUserId = null);

    Task<Result<IncidentDetailDto>> CreateAsync(IncidentCreateDto request, string userId);

    Task<Result<List<IncidentListDto>>> GetPendingAsync();

    Task<Result<IncidentDetailDto>> ApproveAsync(int id, string approvedByUserId);

    Task<Result<IncidentDetailDto>> RejectAsync(int id, string rejectedByUserId);
}