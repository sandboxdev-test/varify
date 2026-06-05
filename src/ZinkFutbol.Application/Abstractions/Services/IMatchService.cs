using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Matches;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IMatchService
{
    Task<Result<List<MatchListDto>>> GetAllAsync();

    Task<Result<MatchDetailDto>> GetByIdAsync(int id);

    Task<Result<MatchDetailDto>> CreateAsync(MatchCreateDto request);
}