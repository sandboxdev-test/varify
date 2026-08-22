using Varify.Application.Common;
using Varify.Application.DTOs.Stats;

namespace Varify.Application.Abstractions.Services;

public interface IStatsService
{
    Task<Result<StatsPageDto>> GetStatsAsync(bool canViewRestricted);
}
