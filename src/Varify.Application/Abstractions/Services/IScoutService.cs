using Varify.Application.Common;
using Varify.Application.DTOs.Scout;

namespace Varify.Application.Abstractions.Services;

public interface IScoutService
{
    Task<Result<ScoutSearchResultDto>> SearchSimilarPlayersAsync(
        string playerName,
        string mode,
        CancellationToken cancellationToken);
}
