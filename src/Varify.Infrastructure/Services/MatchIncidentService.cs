using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Incidents;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Caching;
using Varify.Infrastructure.Persistence;
using Varify.Application.DTOs.Comments;
using Varify.Application.DTOs.Media;
using Varify.Application.DTOs.Votes;

namespace Varify.Infrastructure.Services;

public class MatchIncidentService : IMatchIncidentService
{
    private readonly VarifyDbContext _context;
    private readonly IMediaService _mediaService;
    private readonly ICommentService _commentService;
    private readonly IMemoryCache _cache;
    private readonly IAuditLogService _auditLogService;
    private readonly IPushNotificationService _pushNotificationService;

    public MatchIncidentService(
        VarifyDbContext context,
        IMediaService mediaService,
        ICommentService commentService,
        IMemoryCache cache,
        IAuditLogService auditLogService,
        IPushNotificationService pushNotificationService)
    {
        _context = context;
        _mediaService = mediaService;
        _commentService = commentService;
        _cache = cache;
        _auditLogService = auditLogService;
        _pushNotificationService = pushNotificationService;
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
    string? currentUserId = null,
    bool isAdminOrModerator = false)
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

        var totalVotes = incident.YesVoteCount + incident.NoVoteCount;

        string? currentUserVote = null;

        if (!string.IsNullOrWhiteSpace(currentUserId))
        {
            currentUserVote = await _context.Votes
                .AsNoTracking()
                .Where(x => x.MatchIncidentId == id && x.UserId == currentUserId)
                .Select(x => x.VoteType.ToString())
                .FirstOrDefaultAsync();
        }

        incident.VoteSummary = new VoteSummaryDto
        {
            IncidentId = id,
            TotalVotes = totalVotes,
            YesVotes = incident.YesVoteCount,
            NoVotes = incident.NoVoteCount,
            YesPercentage = totalVotes == 0 ? 0 : Math.Round((double)incident.YesVoteCount / totalVotes * 100, 2),
            NoPercentage = totalVotes == 0 ? 0 : Math.Round((double)incident.NoVoteCount / totalVotes * 100, 2),
            CurrentUserVote = currentUserVote
        };

        var mediaResult = await _mediaService.GetByIncidentIdAsync(id, currentUserId, isAdminOrModerator);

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

    public async Task<Result<IncidentDetailDto>> CreateAsync(
        IncidentCreateDto request,
        string userId,
        bool isAdminOrModerator = false)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<IncidentDetailDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        if (request.Minute is < 1 or > 130)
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

        if (request.Description is not null && request.Description.Length > 2000)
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
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            RefereeDecision = request.RefereeDecision,
            VarDecision = request.VarDecision,
            Status = isAdminOrModerator ? IncidentStatus.Approved : IncidentStatus.PendingApproval,
            ApprovedAt = isAdminOrModerator ? DateTime.UtcNow : null,
            ApprovedByUserId = isAdminOrModerator ? userId : null,
            CreatedAt = DateTime.UtcNow
        };

        await _context.MatchIncidents.AddAsync(incident);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(incident.Id);
    }

    public async Task<Result<IncidentDetailDto>> UpdateAsync(
        int id,
        IncidentUpdateDto request,
        string actorUserId)
    {
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Result<IncidentDetailDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        if (request.Minute is < 1 or > 130)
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

        if (request.Description is not null && request.Description.Length > 2000)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon açıklaması en fazla 2000 karakter olabilir.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (incident is null)
        {
            return Result<IncidentDetailDto>.Fail("Pozisyon bulunamadı.");
        }

        incident.Minute = request.Minute;
        incident.ExtraMinute = request.ExtraMinute;
        incident.IncidentType = request.IncidentType;
        incident.Title = request.Title.Trim();
        incident.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        incident.RefereeDecision = request.RefereeDecision;
        incident.VarDecision = request.VarDecision;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            actorUserId,
            "IncidentUpdated",
            nameof(MatchIncident),
            incident.Id);

        return await GetByIdAsync(incident.Id, actorUserId, isAdminOrModerator: true);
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

    public async Task<Result<PagedResult<IncidentListDto>>> GetPendingPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _context.MatchIncidents
            .AsNoTracking()
            .Where(x => x.Status == IncidentStatus.PendingApproval && !x.IsDeleted);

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

        return Result<PagedResult<IncidentListDto>>.Ok(new PagedResult<IncidentListDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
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

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            approvedByUserId,
            "IncidentApproved",
            nameof(MatchIncident),
            incident.Id);

        await _pushNotificationService.NotifyUserAsync(
            incident.CreatedByUserId,
            "Pozisyonun onaylandı",
            "Gönderdiğin pozisyon incelendi ve onaylandı.",
            $"/incidents/{incident.Id}");

        return await GetByIdAsync(incident.Id, isAdminOrModerator: true);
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

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            rejectedByUserId,
            "IncidentRejected",
            nameof(MatchIncident),
            incident.Id);

        return await GetByIdAsync(incident.Id, isAdminOrModerator: true);
    }

    public async Task<Result<bool>> DeleteAsync(int id, string deletedByUserId)
    {
        if (string.IsNullOrWhiteSpace(deletedByUserId))
        {
            return Result<bool>.Fail("Silen kullanıcı bilgisi bulunamadı.");
        }

        var incident = await _context.MatchIncidents
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (incident is null)
        {
            return Result<bool>.Fail("Pozisyon bulunamadı.");
        }

        incident.IsDeleted = true;
        incident.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _cache.ClearHomeFeed();
        _cache.Remove(CacheKeys.AdminDashboard);

        await _auditLogService.LogAsync(
            deletedByUserId,
            "IncidentDeleted",
            nameof(MatchIncident),
            incident.Id);

        return Result<bool>.Ok(true, "Pozisyon silindi.");
    }
}
