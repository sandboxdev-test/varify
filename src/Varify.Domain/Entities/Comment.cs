using Varify.Domain.Common;

namespace Varify.Domain.Entities;

public class Comment : SoftDeleteEntity
{
    public int MatchIncidentId { get; set; }

    public MatchIncident MatchIncident { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public int? ParentCommentId { get; set; }

    public Comment? ParentComment { get; set; }

    public ICollection<Comment> Replies { get; set; } = new List<Comment>();

    public string Content { get; set; } = null!;

    public int LikeCount { get; set; }

    public string? ExpertName { get; set; }
}
