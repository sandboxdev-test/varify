using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Standings;
using Varify.Domain.Entities;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Integrations.SportApi7;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class StandingsService : IStandingsService
{
    private readonly VarifyDbContext _context;
    private readonly ISportApi7Client _client;
    private readonly ISportApiUsageService _usageService;
    private readonly SportApi7Options _options;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<StandingsService> _logger;

    public StandingsService(
        VarifyDbContext context,
        ISportApi7Client client,
        ISportApiUsageService usageService,
        IOptions<SportApi7Options> options,
        IMemoryCache memoryCache,
        ILogger<StandingsService> logger)
    {
        _context = context;
        _client = client;
        _usageService = usageService;
        _options = options.Value;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<Result<List<StandingDto>>> GetCurrentStandingsAsync()
    {
        var activeSeason = await _context.Seasons
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.StartDate)
            .FirstOrDefaultAsync();

        if (activeSeason is null)
        {
            return Result<List<StandingDto>>.Ok([]);
        }

        var standings = await _context.TeamStandings
            .AsNoTracking()
            .Where(x => x.SeasonId == activeSeason.Id)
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

        return Result<List<StandingDto>>.Ok(standings);
    }

    public async Task<Result<StandingsSyncResultDto>> SyncStandingsAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result<StandingsSyncResultDto>.Fail(
                "SportAPI7 API anahtarı yapılandırılmamış. Render ortam değişkenlerinde SportApi7__ApiKey değerini ayarlayın.");
        }

        var usage = await _usageService.GetCurrentUsageAsync(cancellationToken);

        if (usage.RemainingRequests <= 0)
        {
            return Result<StandingsSyncResultDto>.Fail(
                $"Bu ay için SportAPI7 istek limitine ulaşıldı ({usage.RequestCount}/{usage.MonthlyLimit}). " +
                "Limit her ayın başında otomatik sıfırlanır.");
        }

        var activeSeason = await _context.Seasons
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.StartDate)
            .FirstOrDefaultAsync(cancellationToken);

        if (activeSeason is null || string.IsNullOrWhiteSpace(activeSeason.ExternalId) ||
            !int.TryParse(activeSeason.ExternalId, out var sofaSeasonId))
        {
            return Result<StandingsSyncResultDto>.Fail(
                "Aktif sezon bulunamadı veya SportAPI7 sezon kimliği eksik. Önce Fikstür İçe Aktar ile sezonu senkronize edin.");
        }

        List<SofaStandingsRowDto> rows;

        try
        {
            rows = await _client.GetStandingsAsync(_options.SuperLigTournamentId, sofaSeasonId, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "SportAPI7 standings request failed.");

            return Result<StandingsSyncResultDto>.Fail(
                $"SportAPI7 isteği başarısız oldu (API anahtarı geçersiz olabilir veya aylık istek limiti dolmuş olabilir): {exception.Message}");
        }

        if (rows.Count == 0)
        {
            return Result<StandingsSyncResultDto>.Fail("SportAPI7'den puan durumu verisi alınamadı.");
        }

        var teamIdByExternalId = await _context.Teams
            .Where(x => x.ExternalId != null)
            .ToDictionaryAsync(x => x.ExternalId!, x => x.Id, cancellationToken);

        var existingStandings = await _context.TeamStandings
            .Where(x => x.SeasonId == activeSeason.Id)
            .ToDictionaryAsync(x => x.TeamId, cancellationToken);

        var rowsUpdated = 0;
        var now = DateTime.UtcNow;

        foreach (var row in rows)
        {
            if (!teamIdByExternalId.TryGetValue(row.Team.Id.ToString(), out var teamId))
            {
                _logger.LogWarning("Standings sync skipped unmatched team {TeamName} ({ExternalId}).", row.Team.Name, row.Team.Id);
                continue;
            }

            if (!existingStandings.TryGetValue(teamId, out var standing))
            {
                standing = new TeamStanding
                {
                    SeasonId = activeSeason.Id,
                    TeamId = teamId
                };

                await _context.TeamStandings.AddAsync(standing, cancellationToken);
                existingStandings[teamId] = standing;
            }

            standing.Rank = row.Position;
            standing.Played = row.Matches;
            standing.Won = row.Wins;
            standing.Drawn = row.Draws;
            standing.Lost = row.Losses;
            standing.GoalsFor = row.ScoresFor;
            standing.GoalsAgainst = row.ScoresAgainst;
            standing.Points = row.Points;
            standing.UpdatedAt = now;

            rowsUpdated++;
        }

        await _context.SaveChangesAsync(cancellationToken);

        _memoryCache.ClearHomeFeed();

        return Result<StandingsSyncResultDto>.Ok(new StandingsSyncResultDto
        {
            SeasonName = activeSeason.Name,
            RowsUpdated = rowsUpdated,
            SyncedAt = now
        }, $"Puan durumu senkronize edildi ({rowsUpdated} takım).");
    }
}
