using Varify.Application.Common;
using Varify.Application.DTOs.Standings;

namespace Varify.Application.Abstractions.Services;

public interface IStandingsService
{
    Task<Result<List<StandingDto>>> GetCurrentStandingsAsync();

    Task<Result<StandingsSyncResultDto>> SyncStandingsAsync(CancellationToken cancellationToken);
}
