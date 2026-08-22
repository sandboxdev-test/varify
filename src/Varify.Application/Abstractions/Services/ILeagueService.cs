using Varify.Application.Common;
using Varify.Application.DTOs.Leagues;

namespace Varify.Application.Abstractions.Services;

public interface ILeagueService
{
    Task<Result<List<LeagueDto>>> GetAllAsync();

    Task<Result<LeagueDto>> GetByIdAsync(int id);

    Task<Result<LeagueDto>> CreateAsync(LeagueCreateDto request);

    Task<Result<LeagueDto>> UpdateAsync(int id, LeagueUpdateDto request);

    Task<Result<bool>> DeleteAsync(int id);
}
