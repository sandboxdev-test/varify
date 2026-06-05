using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Votes;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface IVoteService
{
    Task<Result<VoteSummaryDto>> VoteAsync(int incidentId, VoteCreateDto request, string userId);

    Task<Result<VoteSummaryDto>> GetSummaryAsync(int incidentId, string? userId = null);
}