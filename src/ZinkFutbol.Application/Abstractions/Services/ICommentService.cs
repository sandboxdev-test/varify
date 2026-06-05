using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.DTOs.Comments;

namespace ZinkFutbol.Application.Abstractions.Services;

public interface ICommentService
{
    Task<Result<List<CommentDto>>> GetByIncidentIdAsync(int incidentId);

    Task<Result<CommentDto>> CreateAsync(
        int incidentId,
        CommentCreateDto request,
        string userId);

    Task<Result<CommentDto>> ReplyAsync(
        int parentCommentId,
        CommentCreateDto request,
        string userId);
}