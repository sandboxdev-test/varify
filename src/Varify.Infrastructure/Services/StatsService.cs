using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Stats;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class StatsService : IStatsService
{
    private const int TopCount = 10;

    private readonly VarifyDbContext _context;
    private readonly IMemoryCache _cache;

    public StatsService(VarifyDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Result<StatsPageDto>> GetStatsAsync(bool canViewRestricted)
    {
        var cacheKey = canViewRestricted ? CacheKeys.StatsRestricted : CacheKeys.StatsPublic;

        if (_cache.TryGetValue(cacheKey, out StatsPageDto? cached) && cached is not null)
        {
            return Result<StatsPageDto>.Ok(cached);
        }

        var incidentQuery = _context.MatchIncidents
            .AsNoTracking()
            .Where(x =>
                x.Status == IncidentStatus.Approved &&
                !x.IsDeleted &&
                !x.Match.IsDeleted &&
                (canViewRestricted || x.Match.Visibility == MatchVisibility.Public));

        var incidentRawData = await incidentQuery
            .Select(x => new
            {
                x.Id,
                x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                x.Title,
                IncidentType = x.IncidentType.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count
            })
            .ToListAsync();

        var topByVotes = incidentRawData
            .OrderByDescending(x => x.VoteCount)
            .ThenByDescending(x => x.CommentCount)
            .Take(TopCount)
            .Select(x => new TopIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Title = x.Title,
                IncidentType = x.IncidentType,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount
            })
            .ToList();

        var topByComments = incidentRawData
            .OrderByDescending(x => x.CommentCount)
            .ThenByDescending(x => x.VoteCount)
            .Take(TopCount)
            .Select(x => new TopIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Title = x.Title,
                IncidentType = x.IncidentType,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount
            })
            .ToList();

        var topContributors = await _context.MatchIncidents
            .AsNoTracking()
            .Where(x => x.Status == IncidentStatus.Approved && !x.IsDeleted)
            .GroupBy(x => x.CreatedByUserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(TopCount)
            .Join(
                _context.Users.AsNoTracking(),
                incident => incident.UserId,
                user => user.Id,
                (incident, user) => new TopContributorDto
                {
                    UserId = user.Id,
                    DisplayName = user.DisplayName,
                    ApprovedIncidentCount = incident.Count
                })
            .ToListAsync();

        var result = new StatsPageDto
        {
            TopIncidentsByVotes = topByVotes,
            TopIncidentsByComments = topByComments,
            TopContributors = topContributors,
            TotalIncidents = incidentRawData.Count,
            TotalVotes = incidentRawData.Sum(x => x.VoteCount),
            TotalComments = incidentRawData.Sum(x => x.CommentCount)
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

        return Result<StatsPageDto>.Ok(result);
    }
}
