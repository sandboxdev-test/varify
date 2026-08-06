using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Admin;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Identity;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Persistence.Extensions;

namespace Varify.Infrastructure.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly VarifyDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMemoryCache _cache;

    public AdminDashboardService(
        VarifyDbContext context,
        UserManager<ApplicationUser> userManager,
        IMemoryCache cache)
    {
        _context = context;
        _userManager = userManager;
        _cache = cache;
    }

    public async Task<Result<AdminDashboardDto>> GetDashboardAsync()
    {
        if (_cache.TryGetValue(CacheKeys.AdminDashboard, out AdminDashboardDto? cached) && cached is not null)
        {
            return Result<AdminDashboardDto>.Ok(cached);
        }

        var totalUsers = await _userManager.Users.CountAsync();
        var totalTeams = await _context.Teams.CountAsync();
        var totalLeagues = await _context.Leagues.CountAsync();
        var totalSeasons = await _context.Seasons.CountAsync();
        var totalMatches = await _context.Matches.NotDeleted().CountAsync();

        var totalIncidents = await _context.MatchIncidents
            .Where(x => !x.IsDeleted)
            .CountAsync();

        var pendingIncidents = await _context.MatchIncidents
            .Where(x => x.Status == IncidentStatus.PendingApproval && !x.IsDeleted)
            .CountAsync();

        var approvedIncidents = await _context.MatchIncidents
            .Where(x => x.Status == IncidentStatus.Approved && !x.IsDeleted)
            .CountAsync();

        var rejectedIncidents = await _context.MatchIncidents
            .Where(x => x.Status == IncidentStatus.Rejected && !x.IsDeleted)
            .CountAsync();

        var totalComments = await _context.Comments
            .Where(x => !x.IsDeleted)
            .CountAsync();

        var totalVotes = await _context.Votes.CountAsync();

        var recentIncidents = await _context.MatchIncidents
            .AsNoTracking()
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .Select(x => new RecentIncidentDto
            {
                Id = x.Id,
                Title = x.Title,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Status = x.Status.ToString(),
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        var recentMatches = await _context.Matches
            .AsNoTracking()
            .NotDeleted()
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .OrderByDescending(x => x.MatchDate)
            .Take(5)
            .Select(x => new RecentMatchDto
            {
                Id = x.Id,
                HomeTeamName = x.HomeTeam.Name,
                HomeTeamLogoUrl = x.HomeTeam.LogoUrl,
                AwayTeamName = x.AwayTeam.Name,
                AwayTeamLogoUrl = x.AwayTeam.LogoUrl,
                LeagueName = x.Season.League.Name,
                SeasonName = x.Season.Name,
                HomeScore = x.HomeScore,
                AwayScore = x.AwayScore,
                Status = x.Status.ToString(),
                MatchDate = x.MatchDate
            })
            .ToListAsync();

        var dashboard = new AdminDashboardDto
        {
            TotalUsers = totalUsers,
            TotalTeams = totalTeams,
            TotalLeagues = totalLeagues,
            TotalSeasons = totalSeasons,
            TotalMatches = totalMatches,
            TotalIncidents = totalIncidents,
            PendingIncidents = pendingIncidents,
            ApprovedIncidents = approvedIncidents,
            RejectedIncidents = rejectedIncidents,
            TotalComments = totalComments,
            TotalVotes = totalVotes,
            RecentIncidents = recentIncidents,
            RecentMatches = recentMatches
        };

        _cache.Set(CacheKeys.AdminDashboard, dashboard, TimeSpan.FromMinutes(1));

        return Result<AdminDashboardDto>.Ok(dashboard);
    }
}
