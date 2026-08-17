using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Home;
using Varify.Application.DTOs.Standings;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Persistence.Extensions;

namespace Varify.Infrastructure.Services;

public class HomeFeedService : IHomeFeedService
{
    private readonly VarifyDbContext _context;
    private readonly IMemoryCache _cache;

    public HomeFeedService(VarifyDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Result<HomeFeedDto>> GetHomeFeedAsync(bool canViewRestricted)
    {
        var cacheKey = canViewRestricted ? CacheKeys.HomeFeedRestricted : CacheKeys.HomeFeedPublic;

        if (_cache.TryGetValue(cacheKey, out HomeFeedDto? cached) && cached is not null)
        {
            return Result<HomeFeedDto>.Ok(cached);
        }

        var now = DateTime.UtcNow;

        var recentMatches = await _context.Matches
            .AsNoTracking()
            .NotDeleted()
            .VisibleTo(canViewRestricted)
            .Where(x => x.MatchDate <= now)
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderByDescending(x => x.MatchDate)
            .Take(5)
            .Select(x => new HomeFeedMatchDto
            {
                Id = x.Id,
                LeagueName = x.Season.League.Name,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamShortName = x.HomeTeam.ShortName,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamShortName = x.AwayTeam.ShortName,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString()
            })
            .ToListAsync();

        var upcomingFixtures = await _context.Matches
            .AsNoTracking()
            .NotDeleted()
            .VisibleTo(canViewRestricted)
            .Where(x => x.MatchDate > now)
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderBy(x => x.MatchDate)
            .Take(5)
            .Select(x => new HomeFeedMatchDto
            {
                Id = x.Id,
                LeagueName = x.Season.League.Name,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamShortName = x.HomeTeam.ShortName,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamShortName = x.AwayTeam.ShortName,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString()
            })
            .ToListAsync();

        var activeSeasonId = await _context.Seasons
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.StartDate)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync();

        List<StandingDto> standings = activeSeasonId is null
            ? []
            : await _context.TeamStandings
                .AsNoTracking()
                .Where(x => x.SeasonId == activeSeasonId)
                .Include(x => x.Team)
                .OrderBy(x => x.Rank)
                .Select(x => new StandingDto
                {
                    Rank = x.Rank,
                    TeamId = x.TeamId,
                    TeamName = x.Team.Name,
                    TeamShortName = x.Team.ShortName,
                    TeamLogoUrl = x.Team.LogoUrl,
                    Played = x.Played,
                    Won = x.Won,
                    Drawn = x.Drawn,
                    Lost = x.Lost,
                    GoalsFor = x.GoalsFor,
                    GoalsAgainst = x.GoalsAgainst,
                    Points = x.Points
                })
                .ToListAsync();

        var trendIncidentRawData = await _context.MatchIncidents
            .AsNoTracking()
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Where(x =>
                x.Status == IncidentStatus.Approved &&
                !x.IsDeleted &&
                !x.Match.IsDeleted &&
                (canViewRestricted || x.Match.Visibility == MatchVisibility.Public))
            .Select(x => new
            {
                x.Id,
                x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                x.Minute,
                x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                x.Title,
                x.Description,
                RefereeDecision = x.RefereeDecision.ToString(),
                VarDecision = x.VarDecision.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count,
                NoVoteCount = x.Votes.Count(v => v.VoteType == VoteType.No),
                x.CreatedAt
            })
            .OrderByDescending(x => x.VoteCount + x.CommentCount)
            .ThenByDescending(x => x.CreatedAt)
            .Take(10)
            .ToListAsync();

        var trendIncidents = trendIncidentRawData
            .Select(x => new HomeFeedIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType,
                Title = x.Title,
                Description = x.Description,
                RefereeDecision = x.RefereeDecision,
                VarDecision = x.VarDecision,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount,
                NoPercentage = CalculatePercentage(x.NoVoteCount, x.VoteCount)
            })
            .ToList();

        var weeklyAgendaCutoff = DateTime.UtcNow.AddDays(-7);

        var weeklyAgenda = trendIncidentRawData
            .Where(x => x.CreatedAt >= weeklyAgendaCutoff)
            .OrderByDescending(x => x.VoteCount + x.CommentCount)
            .Take(2)
            .Select(x => new HomeFeedIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.MatchTitle,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType,
                Title = x.Title,
                Description = x.Description,
                RefereeDecision = x.RefereeDecision,
                VarDecision = x.VarDecision,
                CommentCount = x.CommentCount,
                VoteCount = x.VoteCount,
                NoPercentage = CalculatePercentage(x.NoVoteCount, x.VoteCount)
            })
            .ToList();

        var result = new HomeFeedDto
        {
            RecentMatches = recentMatches,
            UpcomingFixtures = upcomingFixtures,
            Standings = standings,
            TrendIncidents = trendIncidents,
            WeeklyAgenda = weeklyAgenda,
            TotalMatches = await _context.Matches.CountAsync(x => !x.IsDeleted),
            TotalIncidents = await _context.MatchIncidents.CountAsync(x => !x.IsDeleted),
            TotalVotes = await _context.Votes.CountAsync(),
            TotalComments = await _context.Comments.CountAsync(x => !x.IsDeleted)
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));

        return Result<HomeFeedDto>.Ok(result);
    }

    private static double CalculatePercentage(int part, int total)
    {
        if (total <= 0)
        {
            return 0;
        }

        return Math.Round((double)part / total * 100, 2);
    }
}
