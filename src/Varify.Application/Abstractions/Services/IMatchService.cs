using Varify.Application.Common;
using Varify.Application.DTOs.Matches;

namespace Varify.Application.Abstractions.Services;

public interface IMatchService
{
    Task<Result<List<MatchListDto>>> GetAllAsync();

    Task<Result<PagedResult<MatchListDto>>> GetFilteredAsync(MatchFilterDto filter);

    Task<Result<MatchDetailDto>> GetByIdAsync(int id);

    Task<Result<MatchDetailDto>> CreateAsync(MatchCreateDto request);
}
