namespace Varify.Application.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }

    public int MatchIncidentId { get; set; }

    public string UserId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public int? ParentCommentId { get; set; }

    public string Content { get; set; } = null!;

    public int LikeCount { get; set; }

    public string? ExpertName { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public List<CommentDto> Replies { get; set; } = [];
}
