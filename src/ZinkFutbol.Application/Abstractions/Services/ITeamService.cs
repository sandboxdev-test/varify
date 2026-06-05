using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Teams;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface ITeamService
{
    Task<Result<List<TeamDto>>> GetAllAsync();

    Task<Result<TeamDto>> GetByIdAsync(int id);

    Task<Result<TeamDto>> CreateAsync(TeamCreateDto request);

    Task<Result<TeamDto>> UpdateAsync(int id, TeamUpdateDto request);
}