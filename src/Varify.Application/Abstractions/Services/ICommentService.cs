using Varify.Application.Common;
using Varify.Application.DTOs.Comments;

namespace Varify.Application.Abstractions.Services;

public interface ICommentService
{
    Task<Result<List<CommentDto>>> GetByIncidentIdAsync(int incidentId);

    Task<Result<CommentDto>> CreateAsync(
        int incidentId,
        CommentCreateDto request,
        string userId,
        bool isAdminOrModerator = false);

    Task<Result<CommentDto>> ReplyAsync(
        int parentCommentId,
        CommentCreateDto request,
        string userId);

    Task<Result<CommentDto>> UpdateAsync(
        int commentId,
        CommentUpdateDto request,
        string userId,
        bool isAdminOrModerator);

    Task<Result<bool>> DeleteAsync(int commentId, string userId, bool isAdminOrModerator);
}
