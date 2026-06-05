using Varify.Application.Common;
using Varify.Application.DTOs.Votes;

namespace Varify.Application.Abstractions.Services;

public interface IVoteService
{
    Task<Result<VoteSummaryDto>> VoteAsync(int incidentId, VoteCreateDto request, string userId);

    Task<Result<VoteSummaryDto>> GetSummaryAsync(int incidentId, string? userId = null);
}
