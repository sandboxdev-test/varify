namespace Varify.Web.ViewModels.Incidents;

public class IncidentCommentViewModel
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public int? ParentCommentId { get; set; }

    public string Content { get; set; } = null!;

    public int LikeCount { get; set; }

    public string? ExpertName { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public List<IncidentCommentViewModel> Replies { get; set; } = [];
}
