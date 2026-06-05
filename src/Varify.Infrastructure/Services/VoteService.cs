using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Votes;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class VoteService : IVoteService
{
    private readonly VarifyDbContext _context;

    public VoteService(VarifyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<VoteSummaryDto>> VoteAsync(
        int incidentId,
        VoteCreateDto request,
        string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<VoteSummaryDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == incidentId &&
                !x.IsDeleted);

        if (incident is null)
        {
            return Result<VoteSummaryDto>.Fail("Pozisyon bulunamadı.");
        }

        if (incident.Status != IncidentStatus.Approved)
        {
            return Result<VoteSummaryDto>.Fail("Sadece onaylanmış pozisyonlara oy verilebilir.");
        }

        var existingVote = await _context.Votes
            .FirstOrDefaultAsync(x =>
                x.MatchIncidentId == incidentId &&
                x.UserId == userId);

        if (existingVote is null)
        {
            var vote = new Vote
            {
                MatchIncidentId = incidentId,
                UserId = userId,
                VoteType = request.VoteType,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Votes.AddAsync(vote);
        }
        else
        {
            existingVote.VoteType = request.VoteType;
            existingVote.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return await GetSummaryAsync(incidentId, userId);
    }

    public async Task<Result<VoteSummaryDto>> GetSummaryAsync(
        int incidentId,
        string? userId = null)
    {
        var incidentExists = await _context.MatchIncidents
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id == incidentId &&
                !x.IsDeleted);

        if (!incidentExists)
        {
            return Result<VoteSummaryDto>.Fail("Pozisyon bulunamadı.");
        }

        var votes = await _context.Votes
            .AsNoTracking()
            .Where(x => x.MatchIncidentId == incidentId)
            .ToListAsync();

        var totalVotes = votes.Count;
        var yesVotes = votes.Count(x => x.VoteType == VoteType.Yes);
        var noVotes = votes.Count(x => x.VoteType == VoteType.No);

        var yesPercentage = totalVotes == 0
            ? 0
            : Math.Round((double)yesVotes / totalVotes * 100, 2);

        var noPercentage = totalVotes == 0
            ? 0
            : Math.Round((double)noVotes / totalVotes * 100, 2);

        string? currentUserVote = null;

        if (!string.IsNullOrWhiteSpace(userId))
        {
            currentUserVote = votes
                .FirstOrDefault(x => x.UserId == userId)?
                .VoteType
                .ToString();
        }

        var summary = new VoteSummaryDto
        {
            IncidentId = incidentId,
            TotalVotes = totalVotes,
            YesVotes = yesVotes,
            NoVotes = noVotes,
            YesPercentage = yesPercentage,
            NoPercentage = noPercentage,
            CurrentUserVote = currentUserVote
        };

        return Result<VoteSummaryDto>.Ok(summary);
    }
}
