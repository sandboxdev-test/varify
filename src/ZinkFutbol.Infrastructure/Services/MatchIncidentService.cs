using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Incidents;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Domain.Enums;
using ZinkFutbol.Infrastructure.Persistence;
using ZinkFutbol.Application.DTOs.Comments;
using ZinkFutbol.Application.DTOs.Media;
using ZinkFutbol.Application.DTOs.Votes;

namespace ZinkFutbol.Infrastructure.Services;

public class MatchIncidentService : IMatchIncidentService
{
    private readonly ZinkFutbolDbContext _context;
    private readonly IVoteService _voteService;
    private readonly IMediaService _mediaService;
    private readonly ICommentService _commentService;

    public MatchIncidentService(
        ZinkFutbolDbContext context,
        IVoteService voteService,
        IMediaService mediaService,
        ICommentService commentService)
    {
        _context = context;
        _voteService = voteService;
        _mediaService = mediaService;
        _commentService = commentService;
    }

    public async Task<Result<List<IncidentListDto>>> GetApprovedByMatchIdAsync(int matchId)
    {
        var matchExists = await _context.Matches.AnyAsync(x => x.Id == matchId);

        if (!matchExists)
        {
            return Result<List<IncidentListDto>>.Fail("Maç bulunamadı.");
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
                x.MatchId == matchId &&
                x.Status == IncidentStatus.Approved &&
                !x.IsDeleted)
            .OrderBy(x => x.Minute)
            .ThenBy(x => x.ExtraMinute)
            .Select(x => new IncidentListDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Title = x.Title,
                RefereeDecision = x.RefereeDecision.ToString(),
                VarDecision = x.VarDecision.ToString(),
                Status = x.Status.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<List<IncidentListDto>>.Ok(incidents);
    }

    public async Task<Result<IncidentDetailDto>> GetByIdAsync(
    int id,
    string? currentUserId = null)
    {
        var incident = await _context.MatchIncidents
            .AsNoTracking()
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.Season)
                    .ThenInclude(x => x.League)
            .Include(x => x.Comments)
            .Include(x => x.Votes)
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(x => new IncidentDetailDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                LeagueName = x.Match.Season.League.Name,
                SeasonName = x.Match.Season.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Title = x.Title,
                Description = x.Description,
                RefereeDecision = x.RefereeDecision.ToString(),
                VarDecision = x.VarDecision.ToString(),
                Status = x.Status.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                YesVoteCount = x.Votes.Count(v => v.VoteType == VoteType.Yes),
                NoVoteCount = x.Votes.Count(v => v.VoteType == VoteType.No),
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (incident is null)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon bulunamadı.");
        }

        var voteSummaryResult = await _voteService.GetSummaryAsync(id, currentUserId);

        if (voteSummaryResult.Success)
        {
            incident.VoteSummary = voteSummaryResult.Data;
        }

        var mediaResult = await _mediaService.GetByIncidentIdAsync(id);

        if (mediaResult.Success && mediaResult.Data is not null)
        {
            incident.MediaFiles = mediaResult.Data;
        }

        var commentsResult = await _commentService.GetByIncidentIdAsync(id);

        if (commentsResult.Success && commentsResult.Data is not null)
        {
            incident.Comments = commentsResult.Data;
        }

        return Result<IncidentDetailDto>.Ok(incident);
    }

    public async Task<Result<IncidentDetailDto>> CreateAsync(IncidentCreateDto request, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<IncidentDetailDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        if (request.Minute < 1 || request.Minute > 130)
        {
            return Result<IncidentDetailDto>.Fail("Dakika bilgisi 1 ile 130 arasında olmalıdır.");
        }

        if (request.ExtraMinute is not null && request.ExtraMinute < 1)
        {
            return Result<IncidentDetailDto>.Fail("Uzatma dakikası negatif veya sıfır olamaz.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon başlığı zorunludur.");
        }

        if (request.Title.Length > 200)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon başlığı en fazla 200 karakter olabilir.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon açıklaması zorunludur.");
        }

        if (request.Description.Length > 2000)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon açıklaması en fazla 2000 karakter olabilir.");
        }

        var matchExists = await _context.Matches
            .AnyAsync(x => x.Id == request.MatchId);

        if (!matchExists)
        {
            return Result<IncidentDetailDto>.Fail("Maç bulunamadı.");
        }

        var incident = new MatchIncident
        {
            MatchId = request.MatchId,
            CreatedByUserId = userId,
            Minute = request.Minute,
            ExtraMinute = request.ExtraMinute,
            IncidentType = request.IncidentType,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            RefereeDecision = request.RefereeDecision,
            VarDecision = request.VarDecision,
            Status = IncidentStatus.PendingApproval,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MatchIncidents.AddAsync(incident);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(incident.Id);
    }

    public async Task<Result<List<IncidentListDto>>> GetPendingAsync()
    {
        var incidents = await _context.MatchIncidents
            .AsNoTracking()
            .Include(x => x.Match)
                .ThenInclude(x => x.HomeTeam)
            .Include(x => x.Match)
                .ThenInclude(x => x.AwayTeam)
            .Include(x => x.Comments)
            .Include(x => x.Votes)
            .Where(x =>
                x.Status == IncidentStatus.PendingApproval &&
                !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new IncidentListDto
            {
                Id = x.Id,
                MatchId = x.MatchId,
                MatchTitle = x.Match.HomeTeam.Name + " - " + x.Match.AwayTeam.Name,
                Minute = x.Minute,
                ExtraMinute = x.ExtraMinute,
                IncidentType = x.IncidentType.ToString(),
                Title = x.Title,
                RefereeDecision = x.RefereeDecision.ToString(),
                VarDecision = x.VarDecision.ToString(),
                Status = x.Status.ToString(),
                CommentCount = x.Comments.Count(c => !c.IsDeleted),
                VoteCount = x.Votes.Count,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Result<List<IncidentListDto>>.Ok(incidents);
    }

    public async Task<Result<IncidentDetailDto>> ApproveAsync(int id, string approvedByUserId)
    {
        if (string.IsNullOrWhiteSpace(approvedByUserId))
        {
            return Result<IncidentDetailDto>.Fail("Onaylayan kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (incident is null)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon bulunamadı.");
        }

        if (incident.Status == IncidentStatus.Approved)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon zaten onaylanmış.");
        }

        incident.Status = IncidentStatus.Approved;
        incident.ApprovedAt = DateTime.UtcNow;
        incident.ApprovedByUserId = approvedByUserId;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(incident.Id);
    }

    public async Task<Result<IncidentDetailDto>> RejectAsync(int id, string rejectedByUserId)
    {
        if (string.IsNullOrWhiteSpace(rejectedByUserId))
        {
            return Result<IncidentDetailDto>.Fail("Reddeden kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (incident is null)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon bulunamadı.");
        }

        if (incident.Status == IncidentStatus.Rejected)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon zaten reddedilmiş.");
        }

        incident.Status = IncidentStatus.Rejected;
        incident.ApprovedAt = null;
        incident.ApprovedByUserId = null;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(incident.Id);
    }
}