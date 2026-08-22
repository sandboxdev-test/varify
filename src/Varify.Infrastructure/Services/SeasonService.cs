using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Seasons;
using Varify.Domain.Entities;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class SeasonService : ISeasonService
{
    private readonly VarifyDbContext _context;
    private readonly IMemoryCache _memoryCache;

    public SeasonService(
        VarifyDbContext context,
        IMemoryCache memoryCache)
    {
        _context = context;
        _memoryCache = memoryCache;
    }

    public async Task<Result<List<SeasonDto>>> GetAllAsync()
    {
        var seasons = await _context.Seasons
            .AsNoTracking()
            .Include(x => x.League)
            .OrderByDescending(x => x.StartDate)
            .Select(x => new SeasonDto
            {
                Id = x.Id,
                LeagueId = x.LeagueId,
                LeagueName = x.League.Name,
                Name = x.Name,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Result<List<SeasonDto>>.Ok(seasons);
    }

    public async Task<Result<SeasonDto>> GetByIdAsync(int id)
    {
        var season = await _context.Seasons
            .AsNoTracking()
            .Include(x => x.League)
            .Where(x => x.Id == id)
            .Select(x => new SeasonDto
            {
                Id = x.Id,
                LeagueId = x.LeagueId,
                LeagueName = x.League.Name,
                Name = x.Name,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (season is null)
        {
            return Result<SeasonDto>.Fail("Sezon bulunamadı.");
        }

        return Result<SeasonDto>.Ok(season);
    }

    public async Task<Result<SeasonDto>> GetActiveSeasonAsync()
    {
        var season = await _memoryCache.GetOrCreateAsync(
            CacheKeys.ActiveSeason,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);

                return await _context.Seasons
                    .AsNoTracking()
                    .Include(x => x.League)
                    .Where(x => x.IsActive)
                    .OrderByDescending(x => x.StartDate)
                    .Select(x => new SeasonDto
                    {
                        Id = x.Id,
                        LeagueId = x.LeagueId,
                        LeagueName = x.League.Name,
                        Name = x.Name,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        IsActive = x.IsActive
                    })
                    .FirstOrDefaultAsync();
            });

        if (season is null)
        {
            return Result<SeasonDto>.Fail("Aktif sezon bulunamadı.");
        }

        return Result<SeasonDto>.Ok(season);
    }

    public async Task<Result<SeasonDto>> CreateAsync(SeasonCreateDto request)
    {
        var validationResult = await ValidateSeasonInputAsync(
            request.LeagueId,
            request.Name,
            request.StartDate,
            request.EndDate);

        if (!validationResult.Success)
        {
            return Result<SeasonDto>.Fail(validationResult.Message);
        }

        var exists = await _context.Seasons
            .AsNoTracking()
            .AnyAsync(x =>
                x.LeagueId == request.LeagueId &&
                x.Name.ToLower() == request.Name.Trim().ToLower());

        if (exists)
        {
            return Result<SeasonDto>.Fail("Bu lig için aynı isimde bir sezon zaten var.");
        }

        if (request.IsActive)
        {
            await DeactivateOtherSeasonsAsync(request.LeagueId);
        }

        var season = new Season
        {
            LeagueId = request.LeagueId,
            Name = request.Name.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Seasons.AddAsync(season);
        await _context.SaveChangesAsync();

        ClearSeasonCache();

        return await GetByIdAsync(season.Id);
    }

    public async Task<Result<SeasonDto>> UpdateAsync(int id, SeasonUpdateDto request)
    {
        var validationResult = await ValidateSeasonInputAsync(
            request.LeagueId,
            request.Name,
            request.StartDate,
            request.EndDate);

        if (!validationResult.Success)
        {
            return Result<SeasonDto>.Fail(validationResult.Message);
        }

        var season = await _context.Seasons
            .FirstOrDefaultAsync(x => x.Id == id);

        if (season is null)
        {
            return Result<SeasonDto>.Fail("Sezon bulunamadı.");
        }

        var exists = await _context.Seasons
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.LeagueId == request.LeagueId &&
                x.Name.ToLower() == request.Name.Trim().ToLower());

        if (exists)
        {
            return Result<SeasonDto>.Fail("Bu lig için aynı isimde başka bir sezon zaten var.");
        }

        if (request.IsActive)
        {
            await DeactivateOtherSeasonsAsync(request.LeagueId, id);
        }

        season.LeagueId = request.LeagueId;
        season.Name = request.Name.Trim();
        season.StartDate = request.StartDate;
        season.EndDate = request.EndDate;
        season.IsActive = request.IsActive;
        season.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        ClearSeasonCache();

        return await GetByIdAsync(season.Id);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var season = await _context.Seasons
            .FirstOrDefaultAsync(x => x.Id == id);

        if (season is null)
        {
            return Result<bool>.Fail("Sezon bulunamadı.");
        }

        var hasMatches = await _context.Matches
            .AsNoTracking()
            .AnyAsync(x => x.SeasonId == id);

        if (hasMatches)
        {
            return Result<bool>.Fail("Bu sezona bağlı maçlar var, önce onları silmelisin.");
        }

        var hasStandings = await _context.TeamStandings
            .AsNoTracking()
            .AnyAsync(x => x.SeasonId == id);

        if (hasStandings)
        {
            return Result<bool>.Fail("Bu sezona ait puan durumu kayıtları var, önce onları silmelisin.");
        }

        _context.Seasons.Remove(season);
        await _context.SaveChangesAsync();

        ClearSeasonCache();

        return Result<bool>.Ok(true, "Sezon silindi.");
    }

    private async Task<Result<bool>> ValidateSeasonInputAsync(
        int leagueId,
        string? name,
        DateTime startDate,
        DateTime endDate)
    {
        if (leagueId <= 0)
        {
            return Result<bool>.Fail("Lig seçimi zorunludur.");
        }

        var leagueExists = await _context.Leagues
            .AsNoTracking()
            .AnyAsync(x => x.Id == leagueId);

        if (!leagueExists)
        {
            return Result<bool>.Fail("Seçilen lig bulunamadı.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<bool>.Fail("Sezon adı zorunludur.");
        }

        if (name.Trim().Length > 50)
        {
            return Result<bool>.Fail("Sezon adı en fazla 50 karakter olabilir.");
        }

        if (endDate <= startDate)
        {
            return Result<bool>.Fail("Sezon bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
        }

        return Result<bool>.Ok(true);
    }

    private async Task DeactivateOtherSeasonsAsync(
        int leagueId,
        int? exceptSeasonId = null)
    {
        var query = _context.Seasons
            .Where(x =>
                x.LeagueId == leagueId &&
                x.IsActive);

        if (exceptSeasonId.HasValue)
        {
            query = query.Where(x => x.Id != exceptSeasonId.Value);
        }

        var activeSeasons = await query.ToListAsync();

        foreach (var season in activeSeasons)
        {
            season.IsActive = false;
            season.UpdatedAt = DateTime.UtcNow;
        }
    }

    private void ClearSeasonCache()
    {
        _memoryCache.Remove(CacheKeys.ActiveSeason);
    }
}
