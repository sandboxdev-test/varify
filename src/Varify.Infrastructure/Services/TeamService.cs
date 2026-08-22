using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Teams;
using Varify.Domain.Entities;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class TeamService : ITeamService
{
    private readonly VarifyDbContext _context;
    private readonly IMemoryCache _memoryCache;

    public TeamService(
        VarifyDbContext context,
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
                        LeagueId = x.LeagueId,
                        LeagueName = x.League != null ? x.League.Name : null,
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
                LeagueId = x.LeagueId,
                LeagueName = x.League != null ? x.League.Name : null,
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

        if (request.LeagueId.HasValue)
        {
            var leagueExists = await _context.Leagues
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.LeagueId.Value);

            if (!leagueExists)
            {
                return Result<TeamDto>.Fail("Seçilen lig bulunamadı.");
            }
        }

        var slug = NormalizeSlug(request.Name);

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
            LeagueId = request.LeagueId,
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

        if (request.LeagueId.HasValue)
        {
            var leagueExists = await _context.Leagues
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.LeagueId.Value);

            if (!leagueExists)
            {
                return Result<TeamDto>.Fail("Seçilen lig bulunamadı.");
            }
        }

        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == id);

        if (team is null)
        {
            return Result<TeamDto>.Fail("Takım bulunamadı.");
        }

        var slug = NormalizeSlug(request.Name);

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

        team.LeagueId = request.LeagueId;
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

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == id);

        if (team is null)
        {
            return Result<bool>.Fail("Takım bulunamadı.");
        }

        var hasMatches = await _context.Matches
            .AsNoTracking()
            .AnyAsync(x => x.HomeTeamId == id || x.AwayTeamId == id);

        if (hasMatches)
        {
            return Result<bool>.Fail("Bu takıma bağlı maçlar var, önce onları silmelisin.");
        }

        var hasStandings = await _context.TeamStandings
            .AsNoTracking()
            .AnyAsync(x => x.TeamId == id);

        if (hasStandings)
        {
            return Result<bool>.Fail("Bu takıma ait puan durumu kayıtları var, önce onları silmelisin.");
        }

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();

        ClearTeamCache();

        return Result<bool>.Ok(true, "Takım silindi.");
    }

    private static TeamDto MapToDto(Team team)
    {
        return new TeamDto
        {
            Id = team.Id,
            LeagueId = team.LeagueId,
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
