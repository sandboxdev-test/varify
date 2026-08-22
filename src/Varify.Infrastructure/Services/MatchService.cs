using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Matches;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Persistence.Extensions;

namespace Varify.Infrastructure.Services;

public class MatchService : IMatchService
{
    private readonly VarifyDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IAuditLogService _auditLogService;
    private readonly IFileStorageService _fileStorageService;

    public MatchService(
        VarifyDbContext context,
        IMemoryCache cache,
        IAuditLogService auditLogService,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _cache = cache;
        _auditLogService = auditLogService;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<PagedResult<MatchListDto>>> GetFilteredAsync(MatchFilterDto filter, bool canViewRestricted)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);

        var query = _context.Matches.AsNoTracking().NotDeleted().VisibleTo(canViewRestricted);

        if (filter.LeagueId.HasValue)
        {
            query = query.Where(x => x.Season.LeagueId == filter.LeagueId.Value);
        }

        if (filter.TeamId.HasValue)
        {
            query = query.Where(x =>
                x.HomeTeamId == filter.TeamId.Value ||
                x.AwayTeamId == filter.TeamId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(x =>
                x.HomeTeam.Name.ToLower().Contains(search) ||
                x.AwayTeam.Name.ToLower().Contains(search) ||
                x.StadiumName!.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync();

        var now = DateTime.UtcNow;

        var items = await query
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderByDescending(x => x.MatchDate <= now)
            .ThenByDescending(x => x.MatchDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MatchListDto
            {
                Id = x.Id,
                SeasonId = x.SeasonId,
                LeagueName = x.Season.League.Name,
                SeasonName = x.Season.Name,
                HomeTeamId = x.HomeTeamId,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamLogoUrl = x.HomeTeam.LogoUrl,
                AwayTeamId = x.AwayTeamId,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamLogoUrl = x.AwayTeam.LogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString(),
                Visibility = x.Visibility.ToString()
            })
            .ToListAsync();

        return Result<PagedResult<MatchListDto>>.Ok(new PagedResult<MatchListDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<List<MatchListDto>>> GetAllAsync(bool canViewRestricted)
    {
        var now = DateTime.UtcNow;

        var matches = await _context.Matches
            .AsNoTracking()
            .NotDeleted()
            .VisibleTo(canViewRestricted)
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderByDescending(x => x.MatchDate <= now)
            .ThenByDescending(x => x.MatchDate)
            .Select(x => new MatchListDto
            {
                Id = x.Id,
                SeasonId = x.SeasonId,
                LeagueName = x.Season.League.Name,
                SeasonName = x.Season.Name,
                HomeTeamId = x.HomeTeamId,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamLogoUrl = x.HomeTeam.LogoUrl,
                AwayTeamId = x.AwayTeamId,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamLogoUrl = x.AwayTeam.LogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString(),
                Visibility = x.Visibility.ToString()
            })
            .ToListAsync();

        return Result<List<MatchListDto>>.Ok(matches);
    }

    public async Task<Result<MatchDetailDto>> GetByIdAsync(int id, bool canViewRestricted)
    {
        var match = await _context.Matches
            .AsNoTracking()
            .NotDeleted()
            .VisibleTo(canViewRestricted)
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .Include(x => x.Incidents)
            .Where(x => x.Id == id)
            .Select(x => new MatchDetailDto
            {
                Id = x.Id,
                SeasonId = x.SeasonId,
                LeagueName = x.Season.League.Name,
                SeasonName = x.Season.Name,
                HomeTeamId = x.HomeTeamId,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamLogoUrl = x.HomeTeam.LogoUrl,
                AwayTeamId = x.AwayTeamId,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamLogoUrl = x.AwayTeam.LogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                StadiumName = x.StadiumName,
                RefereeName = x.RefereeName,
                VarRefereeName = x.VarRefereeName,
                AssistantReferee1Name = x.AssistantReferee1Name,
                AssistantReferee2Name = x.AssistantReferee2Name,
                FourthOfficialName = x.FourthOfficialName,
                AvarRefereeName = x.AvarRefereeName,
                ObserverName = x.ObserverName,
                Delegate1Name = x.Delegate1Name,
                Delegate2Name = x.Delegate2Name,
                Delegate3Name = x.Delegate3Name,
                Delegate4Name = x.Delegate4Name,
                Status = x.Status.ToString(),
                Visibility = x.Visibility.ToString(),
                IncidentCount = x.Incidents.Count
            })
            .FirstOrDefaultAsync();

        if (match is null)
        {
            return Result<MatchDetailDto>.Fail("Maç bulunamadı.");
        }

        return Result<MatchDetailDto>.Ok(match);
    }

    public async Task<Result<PagedResult<AdminMatchListDto>>> GetAllForAdminAsync(
        bool includeDeleted,
        int? teamId,
        string? search,
        int page,
        int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _context.Matches.AsNoTracking().AsQueryable();

        if (!includeDeleted)
        {
            query = query.NotDeleted();
        }

        if (teamId.HasValue)
        {
            query = query.Where(x => x.HomeTeamId == teamId.Value || x.AwayTeamId == teamId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            query = query.Where(x =>
                x.HomeTeam.Name.ToLower().Contains(term) ||
                x.AwayTeam.Name.ToLower().Contains(term) ||
                (x.HomeTeam.Name + " - " + x.AwayTeam.Name).ToLower().Contains(term) ||
                (x.AwayTeam.Name + " - " + x.HomeTeam.Name).ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync();

        var now = DateTime.UtcNow;

        var matches = await query
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderByDescending(x => x.MatchDate <= now)
            .ThenByDescending(x => x.MatchDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AdminMatchListDto
            {
                Id = x.Id,
                LeagueName = x.Season.League.Name,
                SeasonName = x.Season.Name,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamLogoUrl = x.HomeTeam.LogoUrl,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamLogoUrl = x.AwayTeam.LogoUrl,
                MatchDate = x.MatchDate,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString(),
                Visibility = x.Visibility.ToString(),
                IsDeleted = x.IsDeleted,
                DeletedAt = x.DeletedAt
            })
            .ToListAsync();

        return Result<PagedResult<AdminMatchListDto>>.Ok(new PagedResult<AdminMatchListDto>
        {
            Items = matches,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<MatchDetailDto>> CreateAsync(MatchCreateDto request)
    {
        if (request.HomeTeamId == request.AwayTeamId)
        {
            return Result<MatchDetailDto>.Fail("Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        var seasonExists = await _context.Seasons
            .AnyAsync(x => x.Id == request.SeasonId);

        if (!seasonExists)
        {
            return Result<MatchDetailDto>.Fail("Sezon bulunamadı.");
        }

        var homeTeamExists = await _context.Teams
            .AnyAsync(x => x.Id == request.HomeTeamId);

        if (!homeTeamExists)
        {
            return Result<MatchDetailDto>.Fail("Ev sahibi takım bulunamadı.");
        }

        var awayTeamExists = await _context.Teams
            .AnyAsync(x => x.Id == request.AwayTeamId);

        if (!awayTeamExists)
        {
            return Result<MatchDetailDto>.Fail("Deplasman takımı bulunamadı.");
        }

        var matchDate = DateTime.SpecifyKind(request.MatchDate, DateTimeKind.Utc);

        var match = new Match
        {
            SeasonId = request.SeasonId,
            HomeTeamId = request.HomeTeamId,
            AwayTeamId = request.AwayTeamId,
            MatchDate = matchDate,
            HomeScore = request.HomeScore,
            AwayScore = request.AwayScore,
            StadiumName = request.StadiumName,
            RefereeName = request.RefereeName,
            VarRefereeName = request.VarRefereeName,
            AssistantReferee1Name = request.AssistantReferee1Name,
            AssistantReferee2Name = request.AssistantReferee2Name,
            FourthOfficialName = request.FourthOfficialName,
            AvarRefereeName = request.AvarRefereeName,
            ObserverName = request.ObserverName,
            Delegate1Name = request.Delegate1Name,
            Delegate2Name = request.Delegate2Name,
            Delegate3Name = request.Delegate3Name,
            Delegate4Name = request.Delegate4Name,
            Status = MatchStatus.Scheduled,
            Visibility = request.Visibility,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Matches.AddAsync(match);
        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        return await GetByIdAsync(match.Id, canViewRestricted: true);
    }

    public async Task<Result<MatchDetailDto>> UpdateAsync(int id, MatchUpdateDto request, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<MatchDetailDto>.Fail("Geçersiz istek.");
        }

        if (request.HomeTeamId == request.AwayTeamId)
        {
            return Result<MatchDetailDto>.Fail("Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (match is null)
        {
            return Result<MatchDetailDto>.Fail("Maç bulunamadı.");
        }

        var seasonExists = await _context.Seasons
            .AnyAsync(x => x.Id == request.SeasonId);

        if (!seasonExists)
        {
            return Result<MatchDetailDto>.Fail("Sezon bulunamadı.");
        }

        var homeTeamExists = await _context.Teams
            .AnyAsync(x => x.Id == request.HomeTeamId);

        if (!homeTeamExists)
        {
            return Result<MatchDetailDto>.Fail("Ev sahibi takım bulunamadı.");
        }

        var awayTeamExists = await _context.Teams
            .AnyAsync(x => x.Id == request.AwayTeamId);

        if (!awayTeamExists)
        {
            return Result<MatchDetailDto>.Fail("Deplasman takımı bulunamadı.");
        }

        var oldMatchDate = match.MatchDate;

        match.SeasonId = request.SeasonId;
        match.HomeTeamId = request.HomeTeamId;
        match.AwayTeamId = request.AwayTeamId;
        match.MatchDate = DateTime.SpecifyKind(request.MatchDate, DateTimeKind.Utc);
        match.HomeScore = request.HomeScore;
        match.AwayScore = request.AwayScore;
        match.StadiumName = request.StadiumName;
        match.RefereeName = request.RefereeName;
        match.VarRefereeName = request.VarRefereeName;
        match.AssistantReferee1Name = request.AssistantReferee1Name;
        match.AssistantReferee2Name = request.AssistantReferee2Name;
        match.FourthOfficialName = request.FourthOfficialName;
        match.AvarRefereeName = request.AvarRefereeName;
        match.ObserverName = request.ObserverName;
        match.Delegate1Name = request.Delegate1Name;
        match.Delegate2Name = request.Delegate2Name;
        match.Delegate3Name = request.Delegate3Name;
        match.Delegate4Name = request.Delegate4Name;
        match.Visibility = request.Visibility;
        match.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            actorUserId,
            "MatchUpdated",
            nameof(Match),
            match.Id,
            $"OldMatchDate={oldMatchDate:O}; NewMatchDate={match.MatchDate:O}");

        return await GetByIdAsync(match.Id, canViewRestricted: true);
    }

    public async Task<Result<bool>> DeleteAsync(int id, string deletedByUserId)
    {
        if (string.IsNullOrWhiteSpace(deletedByUserId))
        {
            return Result<bool>.Fail("Silen kullanıcı bilgisi bulunamadı.");
        }

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (match is null)
        {
            return Result<bool>.Fail("Maç bulunamadı.");
        }

        match.IsDeleted = true;
        match.DeletedAt = DateTime.UtcNow;
        match.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            deletedByUserId,
            "MatchDeleted",
            nameof(Match),
            match.Id);

        return Result<bool>.Ok(true, "Maç silindi.");
    }

    public async Task<Result<bool>> RestoreAsync(int id, string restoredByUserId)
    {
        if (string.IsNullOrWhiteSpace(restoredByUserId))
        {
            return Result<bool>.Fail("Geri yükleyen kullanıcı bilgisi bulunamadı.");
        }

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted);

        if (match is null)
        {
            return Result<bool>.Fail("Silinmiş maç bulunamadı.");
        }

        match.IsDeleted = false;
        match.DeletedAt = null;
        match.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            restoredByUserId,
            "MatchRestored",
            nameof(Match),
            match.Id);

        return Result<bool>.Ok(true, "Maç geri yüklendi.");
    }

    public async Task<Result<bool>> PermanentlyDeleteAsync(int id, string deletedByUserId)
    {
        if (string.IsNullOrWhiteSpace(deletedByUserId))
        {
            return Result<bool>.Fail("Silen kullanıcı bilgisi bulunamadı.");
        }

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted);

        if (match is null)
        {
            return Result<bool>.Fail("Kalıcı olarak silinecek maç bulunamadı. Maç önce silinmiş olmalı.");
        }

        var mediaFiles = await _context.MediaFiles
            .Where(x => x.MatchIncident.MatchId == id && x.MediaType != MediaType.ExternalVideoUrl)
            .ToListAsync();

        foreach (var mediaFile in mediaFiles)
        {
            try
            {
                await _fileStorageService.DeleteFileAsync(mediaFile.FilePath);
            }
            catch (Exception)
            {
                // Depo dosyası silinemese bile maç kaydının silinmesi engellenmemeli.
            }
        }

        _context.Matches.Remove(match);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Result<bool>.Fail("Maç silinemedi, hâlâ başka bir kayıt buna bağlı olabilir.");
        }

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            deletedByUserId,
            "MatchPermanentlyDeleted",
            nameof(Match),
            id);

        return Result<bool>.Ok(true, "Maç kalıcı olarak silindi.");
    }

    public async Task<Result<bool>> SetVisibilityAsync(int id, MatchVisibility visibility, string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<bool>.Fail("Geçersiz istek.");
        }

        var match = await _context.Matches
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (match is null)
        {
            return Result<bool>.Fail("Maç bulunamadı.");
        }

        var oldVisibility = match.Visibility;

        if (oldVisibility == visibility)
        {
            return Result<bool>.Ok(true, "Maç zaten bu görünürlükte.");
        }

        match.Visibility = visibility;
        match.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();

        await _auditLogService.LogAsync(
            actorUserId,
            "MatchVisibilityChanged",
            nameof(Match),
            match.Id,
            $"OldVisibility={oldVisibility}; NewVisibility={visibility}");

        return Result<bool>.Ok(true, "Maç görünürlüğü güncellendi.");
    }

    public async Task<Result<List<string>>> GetDistinctStadiumNamesAsync()
    {
        var stadiumNames = await _context.Matches
            .AsNoTracking()
            .Where(x => x.StadiumName != null && x.StadiumName != "")
            .Select(x => x.StadiumName!)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        return Result<List<string>>.Ok(stadiumNames);
    }
}
