namespace Varify.Application.DTOs.Media;

public class MediaFileDto
{
    public int Id { get; set; }

    public int MatchIncidentId { get; set; }

    public string UploadedByUserId { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSize { get; set; }

    public string MediaType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
