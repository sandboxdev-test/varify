using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Matches;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Domain.Enums;
using ZinkFutbol.Infrastructure.Persistence;

namespace ZinkFutbol.Infrastructure.Services;

public class MatchService : IMatchService
{
    private readonly ZinkFutbolDbContext _context;

    public MatchService(ZinkFutbolDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<MatchListDto>>> GetAllAsync()
    {
        var matches = await _context.Matches
            .AsNoTracking()
            .Include(x => x.Season)
                .ThenInclude(x => x.League)
            .Include(x => x.HomeTeam)
            .Include(x => x.AwayTeam)
            .OrderByDescending(x => x.MatchDate)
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
                Status = x.Status.ToString()
            })
            .ToListAsync();

        return Result<List<MatchListDto>>.Ok(matches);
    }

    public async Task<Result<MatchDetailDto>> GetByIdAsync(int id)
    {
        var match = await _context.Matches
            .AsNoTracking()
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
                Status = x.Status.ToString(),
                IncidentCount = x.Incidents.Count
            })
            .FirstOrDefaultAsync();

        if (match is null)
        {
            return Result<MatchDetailDto>.Fail("Maç bulunamadı.");
        }

        return Result<MatchDetailDto>.Ok(match);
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
            Status = MatchStatus.Scheduled,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Matches.AddAsync(match);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(match.Id);
    }
}