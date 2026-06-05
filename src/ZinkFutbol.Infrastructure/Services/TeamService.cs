using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Teams;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Infrastructure.Caching;
using ZinkFutbol.Infrastructure.Persistence;

namespace ZinkFutbol.Infrastructure.Services;

public class TeamService : ITeamService
{
    private readonly ZinkFutbolDbContext _context;
    private readonly IMemoryCache _memoryCache;

    public TeamService(
        ZinkFutbolDbContext context,
        IMemoryCache memoryCache)
    {
        _context = context;
        _memoryCache = memoryCache;
    }

    public async Task<Result<List<TeamDto>>> GetAllAsync()
    {
        var teams = await _memoryCache.GetOrCreateAsync(
            CacheKeys.TeamsAll,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                return await _context.Teams
                    .AsNoTracking()
                    .OrderBy(x => x.Name)
                    .Select(x => new TeamDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        ShortName = x.ShortName,
                        LogoUrl = x.LogoUrl,
                        PrimaryColor = x.PrimaryColor,
                        SecondaryColor = x.SecondaryColor,
                        Slug = x.Slug
                    })
                    .ToListAsync();
            });

        return Result<List<TeamDto>>.Ok(teams ?? []);
    }

    public async Task<Result<TeamDto>> GetByIdAsync(int id)
    {
        var team = await _context.Teams
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TeamDto
            {
                Id = x.Id,
                Name = x.Name,
                ShortName = x.ShortName,
                LogoUrl = x.LogoUrl,
                PrimaryColor = x.PrimaryColor,
                SecondaryColor = x.SecondaryColor,
                Slug = x.Slug
            })
            .FirstOrDefaultAsync();

        if (team is null)
        {
            return Result<TeamDto>.Fail("Takım bulunamadı.");
        }

        return Result<TeamDto>.Ok(team);
    }

    public async Task<Result<TeamDto>> CreateAsync(TeamCreateDto request)
    {
        var validationResult = ValidateTeamInput(
            request.Name,
            request.ShortName);

        if (!validationResult.Success)
        {
            return Result<TeamDto>.Fail(validationResult.Message);
        }

        var slug = NormalizeSlug(
            string.IsNullOrWhiteSpace(request.Slug)
                ? request.Name
                : request.Slug);

        var nameExists = await _context.Teams
            .AsNoTracking()
            .AnyAsync(x => x.Name.ToLower() == request.Name.Trim().ToLower());

        if (nameExists)
        {
            return Result<TeamDto>.Fail("Bu isimde bir takım zaten var.");
        }

        var slugExists = await _context.Teams
            .AsNoTracking()
            .AnyAsync(x => x.Slug.ToLower() == slug.ToLower());

        if (slugExists)
        {
            return Result<TeamDto>.Fail("Bu slug değerine sahip bir takım zaten var.");
        }

        var team = new Team
        {
            Name = request.Name.Trim(),
            ShortName = request.ShortName.Trim().ToUpperInvariant(),
            LogoUrl = NormalizeNullable(request.LogoUrl),
            PrimaryColor = NormalizeNullable(request.PrimaryColor),
            SecondaryColor = NormalizeNullable(request.SecondaryColor),
            Slug = slug,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();

        ClearTeamCache();

        return Result<TeamDto>.Ok(MapToDto(team), "Takım oluşturuldu.");
    }

    public async Task<Result<TeamDto>> UpdateAsync(int id, TeamUpdateDto request)
    {
        var validationResult = ValidateTeamInput(
            request.Name,
            request.ShortName);

        if (!validationResult.Success)
        {
            return Result<TeamDto>.Fail(validationResult.Message);
        }

        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == id);

        if (team is null)
        {
            return Result<TeamDto>.Fail("Takım bulunamadı.");
        }

        var slug = NormalizeSlug(
            string.IsNullOrWhiteSpace(request.Slug)
                ? request.Name
                : request.Slug);

        var nameExists = await _context.Teams
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.Name.ToLower() == request.Name.Trim().ToLower());

        if (nameExists)
        {
            return Result<TeamDto>.Fail("Bu isimde başka bir takım zaten var.");
        }

        var slugExists = await _context.Teams
            .AsNoTracking()
            .AnyAsync(x =>
                x.Id != id &&
                x.Slug.ToLower() == slug.ToLower());

        if (slugExists)
        {
            return Result<TeamDto>.Fail("Bu slug değerine sahip başka bir takım zaten var.");
        }

        team.Name = request.Name.Trim();
        team.ShortName = request.ShortName.Trim().ToUpperInvariant();
        team.LogoUrl = NormalizeNullable(request.LogoUrl);
        team.PrimaryColor = NormalizeNullable(request.PrimaryColor);
        team.SecondaryColor = NormalizeNullable(request.SecondaryColor);
        team.Slug = slug;
        team.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        ClearTeamCache();

        return Result<TeamDto>.Ok(MapToDto(team), "Takım güncellendi.");
    }

    private static TeamDto MapToDto(Team team)
    {
        return new TeamDto
        {
            Id = team.Id,
            Name = team.Name,
            ShortName = team.ShortName,
            LogoUrl = team.LogoUrl,
            PrimaryColor = team.PrimaryColor,
            SecondaryColor = team.SecondaryColor,
            Slug = team.Slug
        };
    }

    private static Result<bool> ValidateTeamInput(string? name, string? shortName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<bool>.Fail("Takım adı zorunludur.");
        }

        if (name.Trim().Length > 100)
        {
            return Result<bool>.Fail("Takım adı en fazla 100 karakter olabilir.");
        }

        if (string.IsNullOrWhiteSpace(shortName))
        {
            return Result<bool>.Fail("Kısa ad zorunludur.");
        }

        if (shortName.Trim().Length > 10)
        {
            return Result<bool>.Fail("Kısa ad en fazla 10 karakter olabilir.");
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

    private void ClearTeamCache()
    {
        _memoryCache.Remove(CacheKeys.TeamsAll);
    }
}