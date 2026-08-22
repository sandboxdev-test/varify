using Varify.Application.Common;
using Varify.Application.DTOs.Seasons;

namespace Varify.Application.Abstractions.Services;

public interface ISeasonService
{
    Task<Result<List<SeasonDto>>> GetAllAsync();

    Task<Result<SeasonDto>> GetByIdAsync(int id);

    Task<Result<SeasonDto>> GetActiveSeasonAsync();

    Task<Result<SeasonDto>> CreateAsync(SeasonCreateDto request);

    Task<Result<SeasonDto>> UpdateAsync(int id, SeasonUpdateDto request);

    Task<Result<bool>> DeleteAsync(int id);
}
