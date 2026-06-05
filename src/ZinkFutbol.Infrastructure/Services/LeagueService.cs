using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Leagues;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Infrastructure.Caching;
using ZinkFutbol.Infrastructure.Persistence;

namespace ZinkFutbol.Infrastructure.Services;

public class LeagueService : ILeagueService
{
    private readonly ZinkFutbolDbContext _context;
    private readonly IMemoryCache _memoryCache;

    public LeagueService(
        ZinkFutbolDbContext context,
        IMemoryCache memoryCache)
    {
        _context = context;
        _memoryCache = memoryCache;
    }

    public async Task<Result<List<LeagueDto>>> GetAllAsync()
    {
        var leagues = await _memoryCache.GetOrCreateAsync(
            CacheKeys.LeaguesAll,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                return await _context.Leagues
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new LeagueDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Country = x.Country,
                        LogoUrl = x.LogoUrl,
                        Slug = x.Slug
                    })
                    .ToListAsync();
            });

        return Result<List<LeagueDto>>.Ok(leagues ?? []);
    }

    public async Task<Result<LeagueDto>> GetByIdAsync(int id)
    {
        var league = await _context.Leagues
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new LeagueDto
            {
                Id = x.Id,
                Name = x.Name,
                Country = x.Country,
                LogoUrl = x.LogoUrl,
                Slug = x.Slug
            })
            .FirstOrDefaultAsync();

        if (league is null)
        {
            return Result<LeagueDto>.Fail("Lig bulunamadı.");
        }

        return Result<LeagueDto>.Ok(league);
    }

    public async Task<Result<LeagueDto>> CreateAsync(LeagueCreateDto request)
    {
        var validationResult = ValidateLeagueInput(
            request.Name,
            request.Country);

        if (!validationResult.Success)
        {
            return Result<LeagueDto>.Fail(validationResult.Message);
        }

        var slug = NormalizeSlug(
            string.IsNullOrWhiteSpace(request.Slug)
                ? request.Name
                : request.Slug);

        var nameExists = await _context.Leagues
            .AsNoTracking()
            .AnyAsync(x => x.Name.ToLower() == request.Name.Trim().ToLower());

        if (nameExists)
        {
            return Result<LeagueDto>.Fail("Bu isimde bir lig zaten var.");
        }

        var slugExists = await _context.Leagues
            .AsNoTracking()
            .AnyAsync(x => x.Slug.ToLower() == slug.ToLower());

        if (slugExists)
        {
            return Result<LeagueDto>.Fail("Bu slug değerine sahip bir lig zaten var.");
        }

        var league = new League
        {
            Name = request.Name.Trim(),
            Country = request.Country.Trim(),
            LogoUrl = NormalizeNullable(request.LogoUrl),
            Slug = slug,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Leagues.AddAsync(league);
        await _context.SaveChangesAsync();

        ClearLeagueCache();

        return Result<LeagueDto>.Ok(MapToDto(league), "Lig oluşturuldu.");
    }

    public async Task<Result<LeagueDto>> UpdateAsync(int id, LeagueUpdateDto request)
    {
        var validationResult = ValidateLeagueInput(
            request.Name,
            request.Country);

        if (!validationResult.Success)
        {
            return Result<LeagueDto>.Fail(validationResult.Message);
        }

        var league = await _context.Leagues
            .FirstOrDefaultAsync(x => x.Id == id);

        if (league is null)
        {
            return Result<LeagueDto>.Fail("Lig bulunamadı.");
        }

        var slug = NormalizeSlug(
            string.IsNullOrWhiteSpace(request.Slug)
                ? request.Name
                : request.Slug);

        var nameExists = await _context.Leagues
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.Name.ToLower() == request.Name.Trim().ToLower());

        if (nameExists)
        {
            return Result<LeagueDto>.Fail("Bu isimde başka bir lig zaten var.");
        }

        var slugExists = await _context.Leagues
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.Slug.ToLower() == slug.ToLower());

        if (slugExists)
        {
            return Result<LeagueDto>.Fail("Bu slug değerine sahip başka bir lig zaten var.");
        }

        league.Name = request.Name.Trim();
        league.Country = request.Country.Trim();
        league.LogoUrl = NormalizeNullable(request.LogoUrl);
        league.Slug = slug;
        league.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        ClearLeagueCache();

        return Result<LeagueDto>.Ok(MapToDto(league), "Lig güncellendi.");
    }

    private static LeagueDto MapToDto(League league)
    {
        return new LeagueDto
        {
            Id = league.Id,
            Name = league.Name,
            Country = league.Country,
            LogoUrl = league.LogoUrl,
            Slug = league.Slug
        };
    }

    private static Result<bool> ValidateLeagueInput(string? name, string? country)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<bool>.Fail("Lig adı zorunludur.");
        }

        if (name.Trim().Length > 100)
        {
            return Result<bool>.Fail("Lig adı en fazla 100 karakter olabilir.");
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            return Result<bool>.Fail("Ülke bilgisi zorunludur.");
        }

        if (country.Trim().Length > 100)
        {
            return Result<bool>.Fail("Ülke bilgisi en fazla 100 karakter olabilir.");
        }

        return Result<bool>.Ok(true);
    }

    private static string? NormalizeNullable(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static string NormalizeSlug(string value)
    {
        return value
            .Trim()
            .ToLowerInvariant()
            .Replace("ğ", "g")
            .Replace("ü", "u")
            .Replace("ş", "s")
            .Replace("ı", "i")
            .Replace("ö", "o")
            .Replace("ç", "c")
            .Replace(" ", "-")
            .Replace("--", "-");
    }

    private void ClearLeagueCache()
    {
        _memoryCache.Remove(CacheKeys.LeaguesAll);
    }
}