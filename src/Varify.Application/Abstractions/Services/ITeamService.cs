using Varify.Application.Common;
using Varify.Application.DTOs.Teams;

namespace Varify.Application.Abstractions.Services;

public interface ITeamService
{
    Task<Result<List<TeamDto>>> GetAllAsync();

    Task<Result<TeamDto>> GetByIdAsync(int id);

    Task<Result<TeamDto>> CreateAsync(TeamCreateDto request);

    Task<Result<TeamDto>> UpdateAsync(int id, TeamUpdateDto request);

    Task<Result<bool>> DeleteAsync(int id);
}
