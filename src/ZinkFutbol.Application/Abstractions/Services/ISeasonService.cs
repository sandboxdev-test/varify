using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Seasons;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface ISeasonService
{
    Task<Result<List<SeasonDto>>> GetAllAsync();

    Task<Result<SeasonDto>> GetByIdAsync(int id);

    Task<Result<SeasonDto>> GetActiveSeasonAsync();

    Task<Result<SeasonDto>> CreateAsync(SeasonCreateDto request);

    Task<Result<SeasonDto>> UpdateAsync(int id, SeasonUpdateDto request);
}