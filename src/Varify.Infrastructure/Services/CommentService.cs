using Microsoft.EntityFrameworkCore;
using Varify.Application.Abstractions.Services;
using Varify.Application.Common;
using Varify.Application.DTOs.Comments;
using Varify.Domain.Entities;
using Varify.Domain.Enums;
using Varify.Infrastructure.Persistence;
using Varify.Infrastructure.Identity;

namespace Varify.Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly VarifyDbContext _context;
    private readonly IAuditLogService _auditLogService;
    private readonly IPushNotificationService _pushNotificationService;

    public CommentService(
        VarifyDbContext context,
        IAuditLogService auditLogService,
        IPushNotificationService pushNotificationService)
    {
        _context = context;
        _auditLogService = auditLogService;
        _pushNotificationService = pushNotificationService;
    }

    public async Task<Result<List<CommentDto>>> GetByIncidentIdAsync(int incidentId)
    {
        var incidentExists = await _context.MatchIncidents
            .AsNoTracking()
            .AnyAsync(x => x.Id == incidentId && !x.IsDeleted);

        if (!incidentExists)
        {
            return Result<List<CommentDto>>.Fail("Pozisyon bulunamadı.");
        }

        var comments = await (
            from comment in _context.Comments.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on comment.UserId equals user.Id
            where comment.MatchIncidentId == incidentId &&
                  !comment.IsDeleted
            orderby comment.CreatedAt
            select new CommentDto
            {
                Id = comment.Id,
                MatchIncidentId = comment.MatchIncidentId,
                UserId = comment.UserId,
                DisplayName = user.DisplayName,
                ParentCommentId = comment.ParentCommentId,
                Content = comment.Content,
                LikeCount = comment.LikeCount,
                ExpertName = comment.ExpertName,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt
            })
            .ToListAsync();

        var mainComments = comments
            .Where(x => x.ParentCommentId == null)
            .ToList();

        var replies = comments
            .Where(x => x.ParentCommentId != null)
            .ToList();

        foreach (var comment in mainComments)
        {
            comment.Replies = replies
                .Where(x => x.ParentCommentId == comment.Id)
                .OrderBy(x => x.CreatedAt)
                .ToList();
        }

        return Result<List<CommentDto>>.Ok(mainComments);
    }

    public async Task<Result<CommentDto>> CreateAsync(
        int incidentId,
        CommentCreateDto request,
        string userId,
        bool isAdminOrModerator = false)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<CommentDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var validationResult = ValidateContent(request.Content);

        if (!validationResult.Success)
        {
            return validationResult;
        }

        var expertName = isAdminOrModerator ? request.ExpertName?.Trim() : null;

        if (!string.IsNullOrEmpty(expertName) && expertName.Length > 120)
        {
            return Result<CommentDto>.Fail("Hakem adı en fazla 120 karakter olabilir.");
        }

        var incident = await _context.MatchIncidents
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.Id == incidentId &&
                !x.IsDeleted);

        if (incident is null)
        {
            return Result<CommentDto>.Fail("Pozisyon bulunamadı.");
        }

        if (incident.Status != IncidentStatus.Approved)
        {
            return Result<CommentDto>.Fail("Sadece onaylanmış pozisyonlara yorum yapılabilir.");
        }

        var comment = new Comment
        {
            MatchIncidentId = incidentId,
            UserId = userId,
            Content = request.Content.Trim(),
            LikeCount = 0,
            ExpertName = string.IsNullOrEmpty(expertName) ? null : expertName,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();

        var displayName = await _context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => x.DisplayName)
            .FirstOrDefaultAsync();

        return Result<CommentDto>.Ok(
            MapToDto(comment, displayName),
            "Yorum eklendi.");
    }

    public async Task<Result<CommentDto>> ReplyAsync(
        int parentCommentId,
        CommentCreateDto request,
        string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<CommentDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var validationResult = ValidateContent(request.Content);

        if (!validationResult.Success)
        {
            return validationResult;
        }

        var parentComment = await _context.Comments
            .Include(x => x.MatchIncident)
            .FirstOrDefaultAsync(x =>
                x.Id == parentCommentId &&
                !x.IsDeleted);

        if (parentComment is null)
        {
            return Result<CommentDto>.Fail("Ana yorum bulunamadı.");
        }

        if (parentComment.ParentCommentId is not null)
        {
            return Result<CommentDto>.Fail("Cevaba tekrar cevap verilemez. MVP aşamasında sadece 1 seviye cevap destekleniyor.");
        }

        if (parentComment.MatchIncident.Status != IncidentStatus.Approved)
        {
            return Result<CommentDto>.Fail("Sadece onaylanmış pozisyonlarda yorum yapılabilir.");
        }

        var reply = new Comment
        {
            MatchIncidentId = parentComment.MatchIncidentId,
            UserId = userId,
            ParentCommentId = parentComment.Id,
            Content = request.Content.Trim(),
            LikeCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Comments.AddAsync(reply);
        await _context.SaveChangesAsync();

        var displayName = await _context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => x.DisplayName)
            .FirstOrDefaultAsync();

        if (parentComment.UserId != userId)
        {
            await _pushNotificationService.NotifyUserAsync(
                parentComment.UserId,
                "Yorumuna cevap geldi",
                $"{displayName ?? "Bir kullanıcı"} yorumuna cevap verdi.",
                $"/incidents/{parentComment.MatchIncidentId}");
        }

        return Result<CommentDto>.Ok(
            MapToDto(reply, displayName),
            "Cevap eklendi.");
    }

    public async Task<Result<CommentDto>> UpdateAsync(
        int commentId,
        CommentUpdateDto request,
        string userId,
        bool isAdminOrModerator)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<CommentDto>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        var validationResult = ValidateContent(request.Content);

        if (!validationResult.Success)
        {
            return validationResult;
        }

        var comment = await _context.Comments
            .FirstOrDefaultAsync(x => x.Id == commentId && !x.IsDeleted);

        if (comment is null)
        {
            return Result<CommentDto>.Fail("Yorum bulunamadı.");
        }

        if (comment.UserId != userId && !isAdminOrModerator)
        {
            return Result<CommentDto>.Fail("Bu yorumu düzenleme yetkiniz yok.");
        }

        comment.Content = request.Content.Trim();

        if (isAdminOrModerator && comment.ParentCommentId is null)
        {
            var expertName = request.ExpertName?.Trim();

            if (!string.IsNullOrEmpty(expertName) && expertName.Length > 120)
            {
                return Result<CommentDto>.Fail("Hakem adı en fazla 120 karakter olabilir.");
            }

            comment.ExpertName = string.IsNullOrEmpty(expertName) ? null : expertName;
        }

        comment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var displayName = await _context.Users
            .AsNoTracking()
            .Where(x => x.Id == comment.UserId)
            .Select(x => x.DisplayName)
            .FirstOrDefaultAsync();

        await _auditLogService.LogAsync(
            userId,
            "CommentUpdated",
            nameof(Comment),
            comment.Id);

        return Result<CommentDto>.Ok(MapToDto(comment, displayName), "Yorum güncellendi.");
    }

    public async Task<Result<bool>> DeleteAsync(int commentId, string userId, bool isAdminOrModerator)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<bool>.Fail("Kullanıcı bilgisi bulunamadı.");
        }

        if (!isAdminOrModerator)
        {
            return Result<bool>.Fail("Bu yorumu silme yetkiniz yok.");
        }

        var comment = await _context.Comments
            .FirstOrDefaultAsync(x => x.Id == commentId && !x.IsDeleted);

        if (comment is null)
        {
            return Result<bool>.Fail("Yorum bulunamadı.");
        }

        comment.IsDeleted = true;
        comment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditLogService.LogAsync(
            userId,
            "CommentDeleted",
            nameof(Comment),
            comment.Id);

        return Result<bool>.Ok(true, "Yorum silindi.");
    }

    private static Result<CommentDto> ValidateContent(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Result<CommentDto>.Fail("Yorum içeriği boş olamaz.");
        }

        if (content.Length > 1000)
        {
            return Result<CommentDto>.Fail("Yorum en fazla 1000 karakter olabilir.");
        }

        return Result<CommentDto>.Ok(new CommentDto());
    }

    private static CommentDto MapToDto(Comment comment, string? displayName = null)
    {
        return new CommentDto
        {
            Id = comment.Id,
            MatchIncidentId = comment.MatchIncidentId,
            UserId = comment.UserId,
            DisplayName = displayName,
            ParentCommentId = comment.ParentCommentId,
            Content = comment.Content,
            LikeCount = comment.LikeCount,
            ExpertName = comment.ExpertName,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }
}
