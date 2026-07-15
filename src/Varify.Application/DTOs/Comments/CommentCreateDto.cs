namespace Varify.Application.DTOs.Comments;

public class CommentCreateDto
{
    public string Content { get; set; } = null!;

    public string? ExpertName { get; set; }
}
