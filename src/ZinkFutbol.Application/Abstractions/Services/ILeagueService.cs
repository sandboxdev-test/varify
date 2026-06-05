using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Leagues;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface ILeagueService
{
    Task<Result<List<LeagueDto>>> GetAllAsync();

    Task<Result<LeagueDto>> GetByIdAsync(int id);

    Task<Result<LeagueDto>> CreateAsync(LeagueCreateDto request);

    Task<Result<LeagueDto>> UpdateAsync(int id, LeagueUpdateDto request);
}