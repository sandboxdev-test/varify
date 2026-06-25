using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Profile;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence;

namespace Varify.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly VarifyDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileService(
        VarifyDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<Result<ProfileDto>> GetProfileAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<ProfileDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result<ProfileDto>.Fail("Kullanıcı bulunamadı.");
        }

        return await BuildProfileDtoAsync(user);
    }

    public async Task<Result<ProfileDto>> UpdateFavoriteTeamAsync(
        string userId,
        UpdateFavoriteTeamDto request)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<ProfileDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return Result<ProfileDto>.Fail("Kullanıcı bulunamadı.");
        }

        if (request.FavoriteTeamId.HasValue)
        {
            var teamExists = await _context.Teams
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.FavoriteTeamId.Value);

            if (!teamExists)
            {
                return Result<ProfileDto>.Fail("Seçilen takım bulunamadı.");
            }
        }

        user.FavoriteTeamId = request.FavoriteTeamId;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors
                .Select(x => x.Description)
                .ToList();

            return Result<ProfileDto>.Fail("Favori takım güncellenemedi.", errors);
        }

        return await BuildProfileDtoAsync(user);
    }

    public async Task<Result<List<MyIncidentDto>>> GetMyIncidentsAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<List<MyIncidentDto>>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var incidents = await _context.MatchIncidents
            .AsNoTracking()
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Include(x => x.Comments)
            .Include(x => x.Votes)
            .Where(x =>
                x.CreatedByUserId == userId &&
                !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new MyIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Title = x.Title,
                Status = x.Status.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<List<MyIncidentDto>>.Ok(incidents);
    }

    public async Task<Result<PagedResult<MyIncidentDto>>> GetMyIncidentsPagedAsync(
        string userId,
        int page,
        int pageSize)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<PagedResult<MyIncidentDto>>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.MatchIncidents
            .AsNoTracking()
            .Where(x => x.CreatedByUserId == userId && !x.IsDeleted);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Include(x => x.Comments)
            .Include(x => x.Votes)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MyIncidentDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Title = x.Title,
                Status = x.Status.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<PagedResult<MyIncidentDto>>.Ok(new PagedResult<MyIncidentDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    private async Task<Result<ProfileDto>> BuildProfileDtoAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var favoriteTeam = user.FavoriteTeamId.HasValue
            ? await _context.Teams
                .AsNoTracking()
                .Where(x => x.Id == user.FavoriteTeamId.Value)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.ShortName,
                    x.LogoUrl
                })
                .FirstOrDefaultAsync()
            : null;

        var profile = new ProfileDto
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email ?? string.Empty,
            FavoriteTeamId = user.FavoriteTeamId,
            FavoriteTeamName = favoriteTeam?.Name,
            FavoriteTeamShortName = favoriteTeam?.ShortName,
            FavoriteTeamLogoUrl = favoriteTeam?.LogoUrl,
            Roles = roles.ToList(),
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };

        return Result<ProfileDto>.Ok(profile);
    }
}
