using Microsoft.EntityFrameworkCore;
using ZinkFutbol.Application.Abstractions.Services;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Comments;
using ZinkFutbol.Domain.Entities;
using ZinkFutbol.Domain.Enums;
using ZinkFutbol.Infrastructure.Persistence;
using ZinkFutbol.Infrastructure.Identity;

namespace ZinkFutbol.Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly ZinkFutbolDbContext _context;

    public CommentService(ZinkFutbolDbContext context)
    {
        _context = context;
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
                CreatedAt = comment.CreatedAt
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

        return Result<CommentDto>.Ok(
            MapToDto(reply, displayName),
            "Cevap eklendi.");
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
            CreatedAt = comment.CreatedAt
        };
    }
}