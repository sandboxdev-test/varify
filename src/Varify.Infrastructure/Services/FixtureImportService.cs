using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.FixtureImport;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Integrations.SportApi7;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class FixtureImportService : IFixtureImportService
{
    private const string SuperLigSlug = "trendyol-super-lig";

    private readonly VarifyDbContext _context;
    private readonly ISportApi7Client _client;
    private readonly ISportApiUsageService _usageService;
    private readonly SportApi7Options _options;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<FixtureImportService> _logger;

    public FixtureImportService(
        VarifyDbContext context,
        ISportApi7Client client,
        ISportApiUsageService usageService,
        IOptions<SportApi7Options> options,
        IMemoryCache memoryCache,
        ILogger<FixtureImportService> logger)
    {
        _context = context;
        _client = client;
        _usageService = usageService;
        _options = options.Value;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<Result<FixtureImportResultDto>> ImportSuperLigFixtureAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return Result<FixtureImportResultDto>.Fail(
                "SportAPI7 API anahtarı yapılandırılmamış. Render ortam değişkenlerinde SportApi7__ApiKey değerini ayarlayın.");
        }

        var usage = await _usageService.GetCurrentUsageAsync(cancellationToken);

        if (usage.RemainingRequests <= 0)
        {
            return Result<FixtureImportResultDto>.Fail(
                $"Bu ay için SportAPI7 istek limitine ulaşıldı ({usage.RequestCount}/{usage.MonthlyLimit}). " +
                "Limit her ayın başında otomatik sıfırlanır.");
        }

        var tournamentId = _options.SuperLigTournamentId;

        List<SofaTeamDto> sofaTeams;
        League league;
        Season season;
        SofaSeasonDto sofaSeason;
        Dictionary<int, int> teamIdByExternalId;
        int teamsCreated;
        int teamsUpdated;
        List<int> rounds;

        try
        {
            var seasons = await _client.GetSeasonsAsync(tournamentId, cancellationToken);
            var maxSeason = seasons.MaxBy(x => x.Id);

            if (maxSeason is null)
            {
                return Result<FixtureImportResultDto>.Fail("SportAPI7'den sezon bilgisi alınamadı.");
            }

            sofaSeason = maxSeason;

            league = await EnsureLeagueAsync(cancellationToken);
            season = await EnsureSeasonAsync(league, sofaSeason, cancellationToken);

            sofaTeams = await _client.GetTeamsAsync(tournamentId, sofaSeason.Id, cancellationToken);
            (teamIdByExternalId, teamsCreated, teamsUpdated) = await UpsertTeamsAsync(league, sofaTeams, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            rounds = await _client.GetRoundNumbersAsync(tournamentId, sofaSeason.Id, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "SportAPI7 request failed during fixture import setup.");

            return Result<FixtureImportResultDto>.Fail(
                $"SportAPI7 isteği başarısız oldu (API anahtarı geçersiz olabilir veya aylık istek limiti dolmuş olabilir): {exception.Message}");
        }

        if (rounds.Count == 0)
        {
            rounds = Enumerable.Range(1, Math.Max(0, 2 * (sofaTeams.Count - 1))).ToList();
        }

        var matchesCreated = 0;
        var matchesUpdated = 0;
        var roundsSynced = 0;
        string? partialErrorMessage = null;

        foreach (var round in rounds)
        {
            try
            {
                var events = await _client.GetEventsByRoundAsync(tournamentId, sofaSeason.Id, round, cancellationToken);

                foreach (var sofaEvent in events)
                {
                    if (!teamIdByExternalId.TryGetValue(sofaEvent.HomeTeam.Id, out var homeTeamId) ||
                        !teamIdByExternalId.TryGetValue(sofaEvent.AwayTeam.Id, out var awayTeamId))
                    {
                        continue;
                    }

                    var isNew = await UpsertMatchAsync(season.Id, homeTeamId, awayTeamId, sofaEvent, cancellationToken);

                    if (isNew)
                    {
                        matchesCreated++;
                    }
                    else
                    {
                        matchesUpdated++;
                    }
                }

                roundsSynced++;
            }
            catch (HttpRequestException exception)
            {
                _logger.LogWarning(
                    exception,
                    "SportAPI7 fixture import stopped early at round {Round} of season {SeasonId}.",
                    round,
                    sofaSeason.Id);

                partialErrorMessage = exception.Message;
                break;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        ClearCaches();

        var result = new FixtureImportResultDto
        {
            SeasonName = season.Name,
            TeamsCreated = teamsCreated,
            TeamsUpdated = teamsUpdated,
            MatchesCreated = matchesCreated,
            MatchesUpdated = matchesUpdated
        };

        if (partialErrorMessage is not null)
        {
            return Result<FixtureImportResultDto>.Ok(
                result,
                $"Senkron kısmen tamamlandı ({roundsSynced}/{rounds.Count} hafta). Durduruldu: {partialErrorMessage}");
        }

        return Result<FixtureImportResultDto>.Ok(
            result,
            $"Fikstür senkronize edildi ({roundsSynced}/{rounds.Count} hafta).");
    }

    private async Task<League> EnsureLeagueAsync(CancellationToken cancellationToken)
    {
        var league = await _context.Leagues
            .FirstOrDefaultAsync(x => x.Slug == SuperLigSlug, cancellationToken);

        if (league is not null)
        {
            return league;
        }

        league = new League
        {
            Name = "Trendyol Süper Lig",
            Country = "Türkiye",
            Slug = SuperLigSlug,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Leagues.AddAsync(league, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return league;
    }

    private async Task<Season> EnsureSeasonAsync(
        League league,
        SofaSeasonDto sofaSeason,
        CancellationToken cancellationToken)
    {
        var externalId = sofaSeason.Id.ToString();

        var season = await _context.Seasons
            .FirstOrDefaultAsync(x => x.LeagueId == league.Id && x.ExternalId == externalId, cancellationToken);

        if (season is not null)
        {
            return season;
        }

        var (startYear, endYear) = ParseSeasonYears(sofaSeason.Year);
        var name = $"{startYear}/{endYear}";

        var otherActiveSeasons = await _context.Seasons
            .Where(x => x.LeagueId == league.Id && x.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var otherSeason in otherActiveSeasons)
        {
            otherSeason.IsActive = false;
            otherSeason.UpdatedAt = DateTime.UtcNow;
        }

        season = new Season
        {
            LeagueId = league.Id,
            Name = name,
            StartDate = new DateTime(startYear, 8, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(endYear, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            ExternalId = externalId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Seasons.AddAsync(season, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return season;
    }

    private async Task<(Dictionary<int, int> TeamIdByExternalId, int Created, int Updated)> UpsertTeamsAsync(
        League league,
        List<SofaTeamDto> sofaTeams,
        CancellationToken cancellationToken)
    {
        var existingTeams = await _context.Teams.ToListAsync(cancellationToken);

        var teamIdByExternalId = new Dictionary<int, int>();
        var created = 0;
        var updated = 0;

        foreach (var sofaTeam in sofaTeams)
        {
            var externalId = sofaTeam.Id.ToString();

            var match = existingTeams.FirstOrDefault(x => x.ExternalId == externalId) ??
                        existingTeams.FirstOrDefault(x => x.Slug == sofaTeam.Slug) ??
                        existingTeams.FirstOrDefault(x =>
                            NormalizeForMatching(x.Name) == NormalizeForMatching(sofaTeam.Name));

            if (match is not null)
            {
                match.ExternalId = externalId;
                match.LeagueId ??= league.Id;
                match.PrimaryColor ??= sofaTeam.TeamColors?.Primary;
                match.SecondaryColor ??= sofaTeam.TeamColors?.Secondary;
                match.UpdatedAt = DateTime.UtcNow;

                teamIdByExternalId[sofaTeam.Id] = match.Id;
                updated++;

                continue;
            }

            var team = new Team
            {
                LeagueId = league.Id,
                Name = sofaTeam.Name,
                ShortName = string.IsNullOrWhiteSpace(sofaTeam.NameCode)
                    ? sofaTeam.Name[..Math.Min(3, sofaTeam.Name.Length)].ToUpperInvariant()
                    : sofaTeam.NameCode,
                Slug = MakeUniqueSlug(sofaTeam.Slug, existingTeams),
                PrimaryColor = sofaTeam.TeamColors?.Primary,
                SecondaryColor = sofaTeam.TeamColors?.Secondary,
                ExternalId = externalId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            existingTeams.Add(team);
            await _context.Teams.AddAsync(team, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            teamIdByExternalId[sofaTeam.Id] = team.Id;
            created++;
        }

        return (teamIdByExternalId, created, updated);
    }

    private async Task<bool> UpsertMatchAsync(
        int seasonId,
        int homeTeamId,
        int awayTeamId,
        SofaEventDto sofaEvent,
        CancellationToken cancellationToken)
    {
        var externalId = sofaEvent.Id.ToString();

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.ExternalId == externalId, cancellationToken);

        var matchDate = DateTimeOffset.FromUnixTimeSeconds(sofaEvent.StartTimestamp).UtcDateTime;
        var status = MapStatus(sofaEvent.Status.Type);

        if (match is not null)
        {
            match.MatchDate = matchDate;
            match.HomeScore = sofaEvent.HomeScore?.Current;
            match.AwayScore = sofaEvent.AwayScore?.Current;
            match.Status = status;
            match.Round = sofaEvent.RoundInfo?.Round;
            match.UpdatedAt = DateTime.UtcNow;

            return false;
        }

        match = new Match
        {
            SeasonId = seasonId,
            HomeTeamId = homeTeamId,
            AwayTeamId = awayTeamId,
            MatchDate = matchDate,
            HomeScore = sofaEvent.HomeScore?.Current,
            AwayScore = sofaEvent.AwayScore?.Current,
            Status = status,
            Round = sofaEvent.RoundInfo?.Round,
            ExternalId = externalId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Matches.AddAsync(match, cancellationToken);

        return true;
    }

    private static MatchStatus MapStatus(string sofaStatusType)
    {
        return sofaStatusType.ToLowerInvariant() switch
        {
            "notstarted" => MatchStatus.Scheduled,
            "inprogress" => MatchStatus.Live,
            "finished" => MatchStatus.Finished,
            "postponed" => MatchStatus.Postponed,
            "canceled" or "cancelled" => MatchStatus.Cancelled,
            _ => MatchStatus.Scheduled
        };
    }

    private static (int StartYear, int EndYear) ParseSeasonYears(string year)
    {
        var parts = year.Split('/');

        if (parts.Length == 2 &&
            int.TryParse(parts[0], out var startShort) &&
            int.TryParse(parts[1], out var endShort))
        {
            var startYear = 2000 + startShort;
            var endYear = 2000 + endShort;

            return (startYear, endYear);
        }

        var currentYear = DateTime.UtcNow.Year;

        return (currentYear, currentYear + 1);
    }

    private static string NormalizeForMatching(string value)
    {
        var normalized = value
            .Trim()
            .ToLowerInvariant()
            .Replace("ğ", "g")
            .Replace("ü", "u")
            .Replace("ş", "s")
            .Replace("ı", "i")
            .Replace("ö", "o")
            .Replace("ç", "c")
            .Replace(".", "")
            .Replace("-", " ");

        var tokens = normalized
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token is not ("fk" or "jk" or "sk" or "as"))
            .ToArray();

        return string.Join(" ", tokens);
    }

    private static string MakeUniqueSlug(string baseSlug, List<Team> existingTeams)
    {
        var slug = baseSlug;
        var suffix = 2;

        while (existingTeams.Any(x => x.Slug == slug))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return slug;
    }

    private void ClearCaches()
    {
        _memoryCache.Remove(CacheKeys.TeamsAll);
        _memoryCache.Remove(CacheKeys.ActiveSeason);
        _memoryCache.ClearHomeFeed();
        _memoryCache.Remove(CacheKeys.AdminDashboard);
    }
}
